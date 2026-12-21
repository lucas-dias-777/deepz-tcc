<?php
ini_set('display_errors', 0);
error_reporting(0);

session_start();
require_once 'config.php';

function responder($sucesso, $mensagem) {
    header('Content-Type: application/json');
    echo json_encode(['sucesso' => $sucesso, 'mensagem' => $mensagem]);
    exit;
}

if ($_SERVER['REQUEST_METHOD'] === 'POST') {

    $email        = filter_input(INPUT_POST, 'email', FILTER_VALIDATE_EMAIL);
    $senha_atual  = $_POST['senha_atual']    ?? '';
    $nova_senha   = $_POST['nova_senha']     ?? '';
    $confirma     = $_POST['confirma_senha'] ?? '';

    if (!$email) {
        responder(false, "E-mail inválido.");
    }

    if (empty($senha_atual)) {
        responder(false, "Informe sua senha atual.");
    }

    if (strlen($nova_senha) < 6) {
        responder(false, "A nova senha deve ter pelo menos 6 caracteres.");
    }

    if ($nova_senha !== $confirma) {
        responder(false, "As senhas não coincidem.");
    }

    if ($nova_senha === $senha_atual) {
        responder(false, "A nova senha não pode ser igual à senha atual.");
    }

    // Busca o usuário pelo email
    $stmt = sqlsrv_query($conn, "SELECT id_usuario, senha FROM usuarios WHERE email = ?", array($email));
    $usuario = $stmt ? sqlsrv_fetch_array($stmt, SQLSRV_FETCH_ASSOC) : null;

    if (!$usuario) {
        // Mesma mensagem para email não encontrado e senha errada — evita enumerar emails
        responder(false, "Dados inválidos. Verifique e tente novamente.");
    }

    // Verifica se a senha atual confere com o hash do banco
    if (!password_verify($senha_atual, $usuario['senha'])) {
        responder(false, "Dados inválidos. Verifique e tente novamente.");
    }

    // Tudo certo — atualiza com o novo hash
    $hash = password_hash($nova_senha, PASSWORD_DEFAULT);
    $upd  = sqlsrv_query($conn, "UPDATE usuarios SET senha = ? WHERE id_usuario = ?", array($hash, $usuario['id_usuario']));

    if ($upd === false) {
        responder(false, "Erro ao atualizar a senha. Tente novamente.");
    }

    // Se estiver logado, derruba a sessão para forçar novo login com a senha nova
    if (isset($_SESSION['logado'])) {
        session_destroy();
    }

    responder(true, "Senha alterada com sucesso! Redirecionando para o login...");
}
?>
<!DOCTYPE html>
<html lang="pt-BR">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Redefinir Senha - Deepz</title>
    <link rel="stylesheet" href="../css/cadastro.css">
    <style>
        .input-wrapper {
            position: relative;
            width: 100%;
        }
        .input-wrapper input {
            padding-right: 44px;
        }
        .toggle-senha {
            position: absolute;
            right: 14px;
            top: 50%;
            transform: translateY(-50%);
            background: none;
            border: none;
            cursor: pointer;
            color: #a0aec0;
            font-size: 16px;
            padding: 0;
            width: auto;
            box-shadow: none;
            margin: 0;
        }
        .toggle-senha:hover {
            color: #fff;
            transform: translateY(-50%);
            background: none;
            box-shadow: none;
        }
        .separador {
            border: none;
            border-top: 1px solid rgba(255,255,255,0.07);
            margin: 8px 0;
        }
        .label-secao {
            text-align: left;
            font-size: 11px;
            text-transform: uppercase;
            letter-spacing: 1px;
            color: #a0aec0;
            margin-bottom: -4px;
            margin-top: 6px;
        }
    </style>
</head>
<body>

<div class="login-container">
    <h1>Redefinir Senha</h1>

    <p style="color:#a0aec0; font-size:13px; margin-bottom:20px; text-align:center;">
        Para sua segurança, confirme sua identidade antes de trocar a senha.
    </p>

    <form id="form-senha" class="form active" onsubmit="return false">

        <!-- Identificação -->
        <p class="label-secao">Sua conta</p>
        <input type="email" id="email" placeholder="Seu e-mail cadastrado" required>

        <div class="input-wrapper">
            <input type="password" id="senha_atual" placeholder="Senha atual" required>
            <button type="button" class="toggle-senha" onclick="toggleSenha('senha_atual', this)">👁</button>
        </div>

        <hr class="separador">

        <!-- Nova senha -->
        <p class="label-secao">Nova senha</p>
        <div class="input-wrapper">
            <input type="password" id="nova_senha" placeholder="Nova senha (mín. 6 caracteres)" minlength="6" required>
            <button type="button" class="toggle-senha" onclick="toggleSenha('nova_senha', this)">👁</button>
        </div>

        <div class="input-wrapper">
            <input type="password" id="confirma_senha" placeholder="Confirme a nova senha" minlength="6" required>
            <button type="button" class="toggle-senha" onclick="toggleSenha('confirma_senha', this)">👁</button>
        </div>

        <button type="submit" id="btn-redefinir">Redefinir Senha</button>

        <div class="msg-cadastro" id="msg-resultado"></div>
    </form>

    <a href="../login.html" class="btn-criar" style="margin-top:16px;">← Voltar ao Login</a>
</div>

<script src="../javascript/jquery-3.7.1.js"></script>
<script>
    function toggleSenha(id, btn) {
        var campo = document.getElementById(id);
        if (campo.type === 'password') {
            campo.type = 'text';
            btn.textContent = '🙈';
        } else {
            campo.type = 'password';
            btn.textContent = '👁';
        }
    }

    $(document).ready(function() {
        $('#form-senha').on('submit', function(e) {
            e.preventDefault();

            var btn = $('#btn-redefinir');
            var msg = $('#msg-resultado');

            msg.hide().removeClass('erro sucesso');
            btn.text('Aguarde...').prop('disabled', true);

            $.ajax({
                url: 'esqueci_senha.php',
                type: 'POST',
                data: {
                    email:          $('#email').val(),
                    senha_atual:    $('#senha_atual').val(),
                    nova_senha:     $('#nova_senha').val(),
                    confirma_senha: $('#confirma_senha').val()
                },
                dataType: 'json',
                success: function(response) {
                    if (response.sucesso) {
                        msg.addClass('sucesso').html(response.mensagem).fadeIn(300);
                        btn.text('Senha alterada!').prop('disabled', true);
                        setTimeout(function() {
                            window.location.href = '../login.html';
                        }, 2500);
                    } else {
                        msg.addClass('erro').html(response.mensagem).fadeIn(300);
                        btn.text('Redefinir Senha').prop('disabled', false);
                        $('#senha_atual').val('').focus();
                    }
                },
                error: function() {
                    msg.addClass('erro').html('Erro de conexão. Tente novamente.').fadeIn(300);
                    btn.text('Redefinir Senha').prop('disabled', false);
                }
            });
        });
    });
</script>

</body>
</html>