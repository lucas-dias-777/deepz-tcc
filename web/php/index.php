<?php
session_start();
$logado = isset($_SESSION['logado']) && $_SESSION['logado'] === true;
$tipo = $_SESSION['tipo'] ?? null;
?>
<!DOCTYPE html>
<html lang="pt-BR">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Deepz</title>
  <link rel="stylesheet" href="../css/style.css">
  <link rel="stylesheet" href="../css/contato.css">
</head>
<body>

    <nav class="navbar">
    <div class="logo">Deepz</div>

    <ul class="nav-links">
        <li><a href="index.php#inicio">Início</a></li>
        <li><a href="index.php#servicos">Serviços</a></li>
        
        <?php if ($logado): ?>
            <?php if ($tipo === "cliente"): ?>
                <li><a href="orcamento.php">Fazer Orçamento</a></li>
            <?php elseif ($tipo === "motorista"): ?>
                <li><a href="relatorios.php">Relatórios</a></li>
            <?php endif; ?>
        <?php endif; ?>

        <li><a href="index.php#contato">Contato</a></li>
    </ul>

    <div class="auth-buttons">
        <?php if ($logado): ?>
            <span style="color:white; margin-right:10px;">Olá, <?= htmlspecialchars($_SESSION['nome'] ?? explode('@', $_SESSION['usuario'])[0]) ?></span>
            <a href="logout.php" class="btn">Sair</a>
        <?php else: ?>
            <a href="cadastro.php" class="btn">Cadastrar-se</a>
            <a href="../login.html" class="btn">Entrar</a>
        <?php endif; ?>
    </div>
    </nav>

  <section id="inicio" class="hero">
    <div class="overlay"></div>
    <div class="hero-content">
      <h1>Movendo pessoas e negócios com confiança</h1>
      <p>Na Deepz, conectamos motoristas e clientes com segurança, praticidade e agilidade. Transporte, mudança ou viagem em grupo? Conte com a gente.</p>
    </div>
  </section>

  <section id="servicos" class="quem-e">
    <div class="container">
      <h2>O que você é?</h2>
      <p>Escolha abaixo a opção que mais combina com você e veja os benefícios da Deepz.</p>

      <div class="accordion">
        <div class="accordion-item">
          <button class="accordion-header">Caminhoneiro</button>
          <div class="accordion-content">
            <p>Na <strong>Deepz</strong>, o caminhoneiro encontra corridas rápidas e seguras, com rotas inteligentes que economizam tempo e combustível. 
            Suporte 24h e pagamentos justos e transparentes, além de avaliações que ajudam a conquistar mais corridas.</p>
          </div>
        </div>

        <div class="accordion-item">
          <button class="accordion-header">Cliente</button>
          <div class="accordion-content">
            <p>Precisa se mudar, transportar algo ou viajar em grupo? A <strong>Deepz</strong> conecta você ao motorista ideal, com total segurança, 
            transparência e suporte dedicado em cada etapa da sua jornada.</p>
          </div>
        </div>

      </div>

      <a href="servicos.php" class="btn saiba-mais">Saiba Mais</a>
    </div>
  </section>

  <section id="contato" class="secao-contato">
      <div class="container">
          <h2>Dúvidas ou Parcerias?</h2>
          <p>Clique no botão abaixo para falar com nossa equipe especializada.</p>
          
          <button id="btn-abrir-contato" class="btn-contato-main">
              Abrir Formulário de Contato
          </button>

          <div id="wrapper-contato" class="wrapper-contato">
              <form id="form-fale-conosco">
                  <input type="text" name="nome" placeholder="Seu nome" required class="input-deepz">
                  <input type="email" name="email" placeholder="Seu e-mail" required class="input-deepz">
                  <textarea name="mensagem" placeholder="Sua mensagem" required class="input-deepz" style="height: 150px;"></textarea>
                  
                  <button type="submit" id="btn-enviar" class="btn-contato-main" style="width: 100%;">Enviar Mensagem</button>
              </form>
              <div id="msg-sucesso">Mensagem Enviada com Sucesso!</div>
          </div>
      </div>
  </section>

  <!-- footer-->
  <footer class="footer">
    <p>© 2025 Deepz Road • Todos os direitos reservados</p>
  </footer>



  <!--  js da parte do quem é você, que abre e fecha quando clica -->
  <script>
    document.querySelectorAll('.accordion-header').forEach(btn => {
      btn.addEventListener('click', () => {
        const item = btn.closest('.accordion-item');
        const content = item.querySelector('.accordion-content');
        const openItem = document.querySelector('.accordion-item.active');

        // fecha o que já está aberto (se existir e for diferente)
        if (openItem && openItem !== item) {
          openItem.classList.remove('active');
          const openContent = openItem.querySelector('.accordion-content');
          openContent.style.maxHeight = null;
        }

        // alterna o atual
        item.classList.toggle('active');

        if (item.classList.contains('active')) {
          // ajusta a altura conforme conteúdo para animação suave
          content.style.maxHeight = content.scrollHeight + "px";
        } else {
          content.style.maxHeight = null;
        }
      });
    });
  </script>

  

  <script src="../javascript/jquery-3.7.1.js"></script>

  <script>
$(document).ready(function() {
    // Abrir o formulário
    $('#btn-abrir-contato').click(function() {
        $(this).fadeOut(300, function() {
            $('#wrapper-contato').fadeIn(500);
        });
    });

    // Envio via AJAX
    $('#form-fale-conosco').on('submit', function(e) {
        e.preventDefault();

        const btnEnviar = $('#btn-enviar');
        const formData = $(this).serialize();

        btnEnviar.text('Enviando...').prop('disabled', true);

        $.ajax({
            url: 'processa_contato.php',
            type: 'POST',
            data: formData,
            dataType: 'json',
            success: function(response) {
                // 1. Mostrar mensagem de sucesso
                $('#msg-sucesso').fadeIn();
                
                // 2. Limpar os dados do formulário
                $('#form-fale-conosco')[0].reset();

                //esconder a mensagem de sucesso e o formulário após alguns segundos
                setTimeout(function() {
                    $('#msg-sucesso').fadeOut();
                    $('#wrapper-contato').fadeOut(500, function() {
                        $('#btn-abrir-contato').fadeIn(); //volta o botão original
                    });
                    btnEnviar.text('Enviar Mensagem').prop('disabled', false);
                }, 3000);
            },
            error: function() {
                alert('Erro crítico de conexão com o servidor.');
                btnEnviar.text('Enviar Mensagem').prop('disabled', false);
            }
        });
    });
});
</script>
  <script>
  $(document).ready(function() {
      // usando a classe .saiba-mais
      $('.saiba-mais').click(function(e) {
          e.preventDefault();
          
          let perfil = 'cliente'; // Valor padrão
          
          const itemAtivo = $('.accordion-item.active .accordion-header').text().trim().toLowerCase();

          if (itemAtivo === 'caminhoneiro') {
              perfil = 'motorista';
          } else {
              perfil = 'cliente';
          }

          window.location.href = 'servicos.php?perfil=' + perfil;
      });
  });
  </script>
  
</body>
</html>
