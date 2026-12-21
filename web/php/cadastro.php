<!DOCTYPE html>
<html lang="pt-BR">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Deepz - Cadastro</title>
    <link rel="stylesheet" href="/deepz/css/cadastro.css">
    <style>
        /* Mensagem de erro/sucesso embaixo do botão */
        .msg-cadastro {
            display: none;
            margin-top: 12px;
            padding: 12px 16px;
            border-radius: 8px;
            font-size: 14px;
            text-align: center;
        }
        .msg-cadastro.erro {
            background-color: #fde8e8;
            color: #c0392b;
            border: 1px solid #f5c6c6;
        }
        .msg-cadastro.sucesso {
            background-color: #e8f8e8;
            color: #1e8e3e;
            border: 1px solid #b7e4b7;
        }
        .msg-cadastro a {
            color: inherit;
            font-weight: bold;
        }
    </style>
</head>
<body>

    <div class="login-container">

        <h1>Cadastrar-se</h1>

        <div class="tabs">
            <button class="tab active" data-target="cadastro-cliente">Cliente</button>
            <button class="tab" data-target="cadastro-motorista">Motorista</button>
        </div>

        <form id="cadastro-cliente" class="form active">
            <input type="hidden" name="tipo_usuario" value="cliente">
            <input type="text" name="nome_completo" placeholder="Nome Completo" required>      
            <input type="email" name="email" placeholder="Gmail" required>
            <input type="password" name="senha" placeholder="Senha" required>
            <input type="text" name="cpf" id="cpf-cliente" placeholder="000.000.000-00" required>
            
            <label for="data_nasc">Data de Nascimento</label>
            <input type="date" name="data_nasc" required>
            
            <input type="tel" name="telefone" id="tel-cliente" placeholder="(00) 00000-0000" required>

            <button type="submit">Criar Conta</button>
            <div class="msg-cadastro" id="msg-cliente"></div>
            <a href="../login.html" class="btn-criar">Já tenho uma conta → Entrar</a>
        </form>

        <form id="cadastro-motorista" class="form" enctype="multipart/form-data">
            <input type="hidden" name="tipo_usuario" value="motorista">
            
            <input type="text" name="nome_completo" placeholder="Nome Completo" required> 
            <input type="email" name="email" placeholder="Gmail" required>
            <input type="password" name="senha" placeholder="Senha" required>
            <input type="tel" name="telefone" id="tel-motorista" placeholder="(00) 00000-0000" required>
            <input type="text" name="cpf" id="cpf-motorista" placeholder="000.000.000-00" required>

            <input type="text" name="rg_numero" id="rg-motorista" placeholder="00.000.000-0" required>
            
            <label>Foto do RG:</label>
            <div class="upload-box">
                <label class="file-button">
                    Selecionar Foto
                    <input type="file" name="foto_rg" id="input_foto_rg" accept="image/*" required>
                </label>
            </div>
            <img id="preview_foto_rg" class="preview-img" src="#" alt="Pré-visualização RG" style="display: none; max-width: 100%; margin-top: 10px; border-radius: 8px;">

            <label>Data de Nascimento:</label>
            <input type="date" name="data_nascimento" required>

            <input type="text" name="cnh_numero" id="cnh-motorista" placeholder="Número da CNH (11 dígitos)" required>
            <div style="text-align:left; margin-top:4px;">
                <p style="color:#a0aec0; font-size:13px; margin-bottom:10px;">Categoria(s) da CNH:</p>
                    <div class="cnh-categorias">
                        
                        <?php foreach(['A','B','C','D','E'] as $cat): ?>
                        
                        <label class="categoria-item">
                            <input type="checkbox" name="cnh_categoria[]" value="<?= $cat ?>">
                            <span><?= $cat ?></span>
                        </label>

                        <?php endforeach; ?>

                    </div>
            </div>

            <label>Validade da CNH:</label>
            <input type="date" name="cnh_validade" required>

            <label>Foto do Rosto:</label>
            <div class="upload-box">
                <label class="file-button">
                    Selecionar Foto
                    <input type="file" name="foto_rosto" id="input_foto_rosto" accept="image/*" required>
                </label>
            </div>
            <img id="preview_foto_rosto" class="preview-img" src="#" alt="Pré-visualização Rosto" style="display: none; max-width: 100%; margin-top: 10px; border-radius: 8px;">

            <label>Foto da CNH:</label>
            <div class="upload-box">
                <label class="file-button">
                    Selecionar Foto
                    <input type="file" name="foto_cnh" id="input_foto_cnh" accept="image/*" required>
                </label>
            </div>
            <img id="preview_foto_cnh" class="preview-img" src="#" alt="Pré-visualização CNH" style="display: none; max-width: 100%; margin-top: 10px; border-radius: 8px;">

            <label>Validade do Exame Tóxico:</label>
            <input type="date" name="exame_toxico_validade" required>

            <button type="submit">Criar Conta</button>
            <div class="msg-cadastro" id="msg-motorista"></div>
            <a href="../login.html" class="btn-criar">Já tenho uma conta → Entrar</a>
        </form>


        <a href="index.php" class="btn-criar">← Voltar ao site</a>

    </div>

    <script src="../javascript/jquery-3.7.1.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery.mask/1.14.16/jquery.mask.min.js"></script>

    <script>

        const tabs = document.querySelectorAll('.tab');
        const forms = document.querySelectorAll('.form');

        tabs.forEach(tab => {
            tab.addEventListener('click', () => {
                tabs.forEach(t => t.classList.remove('active'));
                tab.classList.add('active');

                forms.forEach(f => f.classList.remove('active'));
                const target = document.getElementById(tab.dataset.target);
                if (target) target.classList.add('active');
            });
        });

        function setupImagePreview(inputId, previewId) {
            const input = document.getElementById(inputId);
            const preview = document.getElementById(previewId);

            if (input && preview) {
                input.addEventListener('change', function(e) {
                    if (e.target.files && e.target.files[0]) {
                        const reader = new FileReader();
                        reader.onload = function(event) {
                            preview.src = event.target.result;
                            preview.style.display = 'block';
                        }
                        reader.readAsDataURL(e.target.files[0]);
                    }
                });
            }
        }

        setupImagePreview('input_foto_rg', 'preview_foto_rg');
        setupImagePreview('input_foto_rosto', 'preview_foto_rosto');
        setupImagePreview('input_foto_cnh', 'preview_foto_cnh');


        function mostrarMensagem(idMsg, texto, tipo) {
            var msg = $('#' + idMsg);
            msg.removeClass('erro sucesso');
            msg.addClass(tipo);
            msg.html(texto);
            msg.fadeIn(300);
        }

        function esconderMensagem(idMsg) {
            $('#' + idMsg).fadeOut(200);
        }


        $(document).ready(function() {

            // ── Máscaras de campo ──────────────────────────────
            // CPF: 000.000.000-00
            $('#cpf-cliente, #cpf-motorista').mask('000.000.000-00');

            // Telefone: aceita celular (11 dig) ou fixo (10 dig)
            var telMaskBehavior = function(val) {
                return val.replace(/\D/g, '').length === 11
                    ? '(00) 00000-0000'
                    : '(00) 0000-00009';
            };
            var telOptions = {
                onKeyPress: function(val, e, field, options) {
                    field.mask(telMaskBehavior(val), options);
                }
            };
            $('#tel-cliente, #tel-motorista').mask(telMaskBehavior, telOptions);

            // RG: 00.000.000-0 (SP) — adapta para outros estados automaticamente
            $('#rg-motorista').mask('00.000.000-0');

            // CNH: 11 dígitos sem formatação especial — só números
            $('#cnh-motorista').mask('00000000000');
            // ───────────────────────────────────────────────────

            // Abre a aba certa se vier ?aba= na URL (ex: ?aba=motorista)
            var abaParam = new URLSearchParams(window.location.search).get('aba');
            if (abaParam) {
                var btnAlvo = $('[data-target="cadastro-' + abaParam + '"]');
                if (btnAlvo.length) btnAlvo.trigger('click');
            }

            var mapeamento = {
                'cadastro-cliente':    'msg-cliente',
                'cadastro-motorista':  'msg-motorista'
            };

            $('.form').on('submit', function(e) {
                e.preventDefault(); // impede o redirecionamento de página

                var formId = $(this).attr('id');
                var idMsg  = mapeamento[formId];
                var btn    = $(this).find('button[type="submit"]');

                // Esconde mensagem anterior e desabilita o botão
                esconderMensagem(idMsg);
                btn.text('Enviando...').prop('disabled', true);

                // FormData funciona com arquivos (foto) também
                var dados = new FormData(this);

                $.ajax({
                    url: 'registrar.php',
                    type: 'POST',
                    data: dados,
                    processData: false,  // necessário para FormData
                    contentType: false,  // necessário para FormData
                    dataType: 'json',
                    success: function(response) {
                        if (response.sucesso) {
                            // Sucesso: mostra mensagem verde e redireciona
                            mostrarMensagem(idMsg, response.mensagem, 'sucesso');
                            setTimeout(function() {
                                window.location.href = 'index.php';
                            }, 3000);
                        } else {
                            // Erro: mostra mensagem vermelha, mantém na página
                            mostrarMensagem(idMsg, response.mensagem, 'erro');
                            btn.text('Criar Conta').prop('disabled', false);
                        }
                    },
                    error: function() {
                        mostrarMensagem(idMsg, 'Erro de conexão com o servidor. Tente novamente.', 'erro');
                        btn.text('Criar Conta').prop('disabled', false);
                    }
                });
            });

        });
    </script>

</body>
</html>