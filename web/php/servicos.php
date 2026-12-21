<!DOCTYPE html>
<html lang="pt-br">
<head>
    <meta charset="UTF-8">
    <title>Deepz - Detalhes dos Serviços</title>
    <link rel="stylesheet" href="../css/style.css">
    <link rel="stylesheet" href="../css/contato.css">
    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
<style>
/* Fundo escuro da página */
body {
    background: #0d1b2a !important;
    margin: 0;
}

.tabs-container {
    background: #0d1b2a !important;
}

/* Títulos brancos */
.tabs-container h2,
.tabs-container h3 {
    color: #ffffff !important;
}

.tabs-container p {
    color: rgba(255,255,255,0.75) !important;
}

/* Cards com imagem de fundo */
.card-bg {
    background-size: cover;
    background-position: center;
    padding: 0 !important;
    min-height: 220px;
    border-radius: 15px;
    overflow: hidden;
    position: relative;
}

.card-overlay {
    position: absolute;
    inset: 0;
    background: rgba(0, 0, 0, 0.52);
    display: flex;
    flex-direction: column;
    justify-content: flex-end;
    padding: 28px;
    border-radius: 15px;
    text-align: left;
    transition: background 0.3s;
}

.card-bg:hover .card-overlay {
    background: rgba(0, 0, 0, 0.38);
}

.card-overlay h4 {
    color: #fff !important;
    font-size: 1.3rem;
    margin-bottom: 8px;
}

.card-overlay p {
    color: rgba(255,255,255,0.88) !important;
    font-size: 0.95rem;
    line-height: 1.5;
    margin: 0;
}

/* Botão voltar no fundo escuro */
.btn-voltar {
    color: rgba(255,255,255,0.7) !important;
    border-color: rgba(255,255,255,0.3) !important;
}
</style>
</head>
<body>

<section class="tabs-container">
    <div class="container">
        <h2 style="font-size: 40px;">Como a Deepz funciona para você?</h2>
        <br><br>
        
        <div class="nav-servicos">
            <button class="tab-btn" data-target="cliente">Para Clientes</button>
            <button class="tab-btn active" data-target="motorista">Para Motoristas</button>
        </div>

        <div id="motorista" class="tab-content active-content">
            <h3>Seja um motorista parceiro</h3>
            <div class="info-grid">
                <div class="card-info card-bg" style="background-image: url('../img/requisitos.png');">
                    <div class="card-overlay">
                        <h4>Requisitos do Veículo</h4>
                        <p>Aceitamos Sedãs, SUVs, Utilitários e Carretos.</p>
                    </div>
                </div>
                <div class="card-info card-bg" style="background-image: url('../img/documentação.png');">
                    <div class="card-overlay">
                        <h4>Documentação</h4>
                        <p>CNH definitiva e válida com EAR.</p>
                    </div>
                </div>
                <div class="card-info card-bg" style="background-image: url('../img/comofunciona.png');">
                    <div class="card-overlay">
                        <h4>Como Funciona</h4>
                        <p>Receba notificações e ganhe por cada serviço.</p>
                    </div>
                </div>
            </div>
            <div style="margin-top: 40px;">
                <a href="cadastro.php?aba=motorista" class="btn-contato-main" style="text-decoration:none;">Quero me cadastrar</a>
            </div>
        </div>

        <div id="cliente" class="tab-content">
            <h3>Soluções de Transporte</h3>
            <div class="info-grid">
                <div class="card-info card-bg" style="background-image: url('../img/caminhaoDeepz.png');">
                    <div class="card-overlay">
                        <h4>Carreta</h4>
                        <p>Ideal para mudanças e materiais pesados até 25.000kg.</p>
                    </div>
                </div>
                <div class="card-info card-bg" style="background-image: url('../img/vanDeepz.png');">
                    <div class="card-overlay">
                        <h4>Van</h4>
                        <p>Entregas rápidas para volumes médios até 1.500kg.</p>
                    </div>
                </div>
            </div>
            <div style="margin-top: 40px;">
                <a href="cadastro.php" class="btn-contato-main" style="text-decoration:none;">Pedir um Deepz</a>
            </div>
        </div>

    </div>
    <div style="margin-top: 20px;">
        <a href="index.php" class="btn-voltar">
            ← Voltar para a página inicial
        </a>
    </div>
</section>

    <script>
    $(document).ready(function(){

        $('.tab-btn').on('click', function(){
            const target = $(this).attr('data-target');

            $('.tab-btn').removeClass('active');
            $(this).addClass('active');

            $('.tab-content').hide().removeClass('active-content');
            $('#' + target).fadeIn(300).addClass('active-content');
        });

        const urlParams = new URLSearchParams(window.location.search);
        const perfil = urlParams.get('perfil');
        
        if (perfil && perfil !== "") {
            $(`.tab-btn[data-target="${perfil}"]`).trigger('click');
        } else {
            $(`.tab-btn[data-target="motorista"]`).trigger('click');
        }
    });
    </script>

</body>
</html>