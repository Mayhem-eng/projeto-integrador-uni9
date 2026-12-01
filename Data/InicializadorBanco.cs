using Microsoft.AspNetCore.Identity;
using MySqlConnector;
using Pizzaria.Models;

namespace Pizzaria.Data
{
    /// <summary>
    /// Executado na inicialização: espera o MySQL responder, cria as tabelas que
    /// ainda não existem e faz a carga inicial (seed) quando o banco está vazio.
    /// </summary>
    public class InicializadorBanco
    {
        public const string AdminEmail = "admin@pizzaria.com";
        public const string AdminSenha = "Admin@123";

        private readonly Banco _banco;
        private readonly IPasswordHasher<Usuario> _hasher;
        private readonly ILogger<InicializadorBanco> _logger;

        public InicializadorBanco(Banco banco, IPasswordHasher<Usuario> hasher, ILogger<InicializadorBanco> logger)
        {
            _banco = banco;
            _hasher = hasher;
            _logger = logger;
        }

        public void Inicializar()
        {
            using var conexao = AguardarBanco();
            CriarTabelas(conexao);
            SemearAdministrador(conexao);
            SemearCardapio(conexao);
        }

        private MySqlConnection AguardarBanco(int tentativas = 30)
        {
            for (int i = 1; ; i++)
            {
                try
                {
                    return _banco.PegarConexao();
                }
                catch (MySqlException ex) when (i < tentativas)
                {
                    _logger.LogWarning("Banco ainda indisponível ({Tentativa}/{Total}): {Mensagem}",
                        i, tentativas, ex.Message);
                    Thread.Sleep(TimeSpan.FromSeconds(2));
                }
            }
        }

        private static void CriarTabelas(MySqlConnection conexao)
        {
            string[] comandos =
            {
                @"CREATE TABLE IF NOT EXISTS usuario (
                    id          INT AUTO_INCREMENT PRIMARY KEY,
                    nome        VARCHAR(100) NOT NULL,
                    email       VARCHAR(150) NOT NULL,
                    senha_hash  VARCHAR(255) NOT NULL,
                    telefone    VARCHAR(20)  NULL,
                    perfil      TINYINT      NOT NULL DEFAULT 0,
                    ativo       TINYINT(1)   NOT NULL DEFAULT 1,
                    criado_em   DATETIME     NOT NULL,
                    CONSTRAINT uq_usuario_email UNIQUE (email)
                  ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4",

                @"CREATE TABLE IF NOT EXISTS categoria (
                    id          INT AUTO_INCREMENT PRIMARY KEY,
                    nome        VARCHAR(60)  NOT NULL,
                    descricao   VARCHAR(200) NULL,
                    CONSTRAINT uq_categoria_nome UNIQUE (nome)
                  ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4",

                @"CREATE TABLE IF NOT EXISTS produto (
                    id              INT AUTO_INCREMENT PRIMARY KEY,
                    nome            VARCHAR(100)  NOT NULL,
                    descricao       VARCHAR(500)  NOT NULL,
                    preco           DECIMAL(10,2) NOT NULL,
                    tamanho         VARCHAR(30)   NOT NULL,
                    categoria_id    INT           NOT NULL,
                    caminho_imagem  VARCHAR(200)  NOT NULL,
                    ativo           TINYINT(1)    NOT NULL DEFAULT 1,
                    destaque        TINYINT(1)    NOT NULL DEFAULT 0,
                    CONSTRAINT fk_produto_categoria FOREIGN KEY (categoria_id)
                        REFERENCES categoria (id) ON DELETE RESTRICT
                  ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4",

                @"CREATE TABLE IF NOT EXISTS pedido (
                    id               INT AUTO_INCREMENT PRIMARY KEY,
                    usuario_id       INT           NULL,
                    nome_cliente     VARCHAR(100)  NOT NULL,
                    telefone         VARCHAR(20)   NOT NULL,
                    endereco         VARCHAR(150)  NOT NULL,
                    numero           VARCHAR(10)   NOT NULL,
                    complemento      VARCHAR(80)   NULL,
                    bairro           VARCHAR(80)   NOT NULL,
                    forma_pagamento  TINYINT       NOT NULL,
                    troco_para       DECIMAL(10,2) NULL,
                    observacao       VARCHAR(300)  NULL,
                    total            DECIMAL(10,2) NOT NULL,
                    status           TINYINT       NOT NULL DEFAULT 0,
                    criado_em        DATETIME      NOT NULL,
                    atualizado_em    DATETIME      NOT NULL,
                    CONSTRAINT fk_pedido_usuario FOREIGN KEY (usuario_id)
                        REFERENCES usuario (id) ON DELETE SET NULL
                  ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4",

                @"CREATE TABLE IF NOT EXISTS item_pedido (
                    id              INT AUTO_INCREMENT PRIMARY KEY,
                    pedido_id       INT           NOT NULL,
                    produto_id      INT           NULL,
                    nome_produto    VARCHAR(100)  NOT NULL,
                    tamanho         VARCHAR(30)   NOT NULL,
                    preco_unitario  DECIMAL(10,2) NOT NULL,
                    quantidade      INT           NOT NULL,
                    CONSTRAINT fk_item_pedido FOREIGN KEY (pedido_id)
                        REFERENCES pedido (id) ON DELETE CASCADE,
                    CONSTRAINT fk_item_produto FOREIGN KEY (produto_id)
                        REFERENCES produto (id) ON DELETE SET NULL
                  ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4"
            };

            foreach (var sql in comandos)
            {
                using var comando = conexao.Comando(sql);
                comando.ExecuteNonQuery();
            }
        }

        private void SemearAdministrador(MySqlConnection conexao)
        {
            using var contagem = conexao.Comando(
                "SELECT COUNT(*) FROM usuario WHERE perfil = @perfil",
                ("@perfil", (int)PerfilUsuario.Administrador));
            if (Convert.ToInt32(contagem.ExecuteScalar()) > 0) return;

            var admin = new Usuario { Nome = "Administrador", Email = AdminEmail, Perfil = PerfilUsuario.Administrador };
            using var comando = conexao.Comando(@"
                INSERT IGNORE INTO usuario (nome, email, senha_hash, telefone, perfil, ativo, criado_em)
                VALUES (@nome, @email, @senha, NULL, @perfil, 1, @criado)",
                ("@nome", admin.Nome), ("@email", admin.Email),
                ("@senha", _hasher.HashPassword(admin, AdminSenha)),
                ("@perfil", (int)admin.Perfil), ("@criado", DateTime.UtcNow));
            if (comando.ExecuteNonQuery() > 0)
                _logger.LogInformation("Seed: administrador padrão criado ({Email}).", AdminEmail);
        }

        private void SemearCardapio(MySqlConnection conexao)
        {
            using var contagem = conexao.Comando(
                "SELECT (SELECT COUNT(*) FROM categoria) + (SELECT COUNT(*) FROM produto)");
            if (Convert.ToInt32(contagem.ExecuteScalar()) > 0) return;

            using var transacao = conexao.BeginTransaction();

            var ids = new Dictionary<string, int>();
            foreach (var (nome, descricao) in DadosIniciais.Categorias)
            {
                using var comando = conexao.Comando(
                    "INSERT INTO categoria (nome, descricao) VALUES (@nome, @descricao)",
                    ("@nome", nome), ("@descricao", descricao));
                comando.Transaction = transacao;
                comando.ExecuteNonQuery();
                ids[nome] = (int)comando.LastInsertedId;
            }

            foreach (var p in DadosIniciais.Produtos)
            {
                using var comando = conexao.Comando(@"
                    INSERT INTO produto (nome, descricao, preco, tamanho, categoria_id, caminho_imagem, ativo, destaque)
                    VALUES (@nome, @descricao, @preco, @tamanho, @categoria, @imagem, 1, @destaque)",
                    ("@nome", p.Nome), ("@descricao", p.Descricao), ("@preco", p.Preco),
                    ("@tamanho", p.Tamanho), ("@categoria", ids[p.Categoria]),
                    ("@imagem", p.Imagem), ("@destaque", p.Destaque));
                comando.Transaction = transacao;
                comando.ExecuteNonQuery();
            }

            transacao.Commit();
            _logger.LogInformation("Seed: {Categorias} categorias e {Produtos} produtos inseridos.",
                DadosIniciais.Categorias.Length, DadosIniciais.Produtos.Length);
        }
    }
}
