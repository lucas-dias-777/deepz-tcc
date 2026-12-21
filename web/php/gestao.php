<?php
session_start();
// Proteção: Só entra se for empresa logada
if (!isset($_SESSION['logado']) || $_SESSION['logado'] !== true || $_SESSION['tipo'] !== 'empresa') {
    header("Location: ../login.html?erro=nao_autorizado");
    exit;
}
?>
<!DOCTYPE html>
<html lang="pt-BR">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Deepz - Gestão Logística</title>
    <link rel="stylesheet" href="../css/style.css">
    <style>
        :root { --laranja: #ff6b00; --escuro: #1a1a1a; }
        body { background: #f9f9f9; font-family: 'Segoe UI', sans-serif; }
        
        .gestao-container { padding: 100px 5% 50px; max-width: 1200px; margin: 0 auto; }
        .header-gestao { display: flex; justify-content: space-between; align-items: center; margin-bottom: 30px; }
        
        /* Cards de Resumo */
        .stats-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 20px; margin-bottom: 40px; }
        .stat-card { background: white; padding: 25px; border-radius: 12px; box-shadow: 0 4px 12px rgba(0,0,0,0.05); border-top: 4px solid var(--laranja); }
        .stat-card h3 { font-size: 14px; color: #666; margin-bottom: 10px; text-transform: uppercase; }
        .stat-card p { font-size: 24px; font-weight: bold; color: var(--escuro); }

        /* Tabela de Monitoramento */
        .monitoramento { background: white; padding: 25px; border-radius: 12px; box-shadow: 0 4px 12px rgba(0,0,0,0.05); }
        .monitoramento h2 { margin-bottom: 20px; color: var(--escuro); border-left: 5px solid var(--laranja); padding-left: 15px; }
        
        table { width: 100%; border-collapse: collapse; margin-top: 10px; }
        th { text-align: left; padding: 15px; background: #f4f4f4; color: #444; }
        td { padding: 15px; border-bottom: 1px solid #eee; font-size: 14px; }
        
        .status { padding: 5px 10px; border-radius: 20px; font-size: 12px; font-weight: bold; }
        .em-transito { background: #fff3e0; color: #ff9800; }
        .concluido { background: #e8f5e9; color: #4caf50; }

        .btn-acao { background: var(--laranja); color: white; border: none; padding: 8px 15px; border-radius: 5px; cursor: pointer; text-decoration: none; font-size: 13px; }
        .btn-voltar { display: inline-block; margin-top: 20px; color: var(--laranja); font-weight: bold; text-decoration: none; }
    </style>
</head>
<body>

    <div class="gestao-container">
        <div class="header-gestao">
            <h1>Painel de Gestão Corporativa</h1>
            <a href="orcamento.php" class="btn-acao" style="padding: 12px 25px;">+ Novo Pedido de Frete</a>
        </div>

        <div class="stats-grid">
            <div class="stat-card">
                <h3>Gastos no Mês</h3>
                <p>R$ 12.450,00</p>
            </div>
            <div class="stat-card">
                <h3>Fretes Ativos</h3>
                <p>04</p>
            </div>
            <div class="stat-card">
                <h3>Motoristas Alocados</h3>
                <p>03</p>
            </div>
            <div class="stat-card">
                <h3>Economia Gerada</h3>
                <p>15%</p>
            </div>
        </div>

        <div class="monitoramento">
            <h2>Monitoramento de Cargas em Tempo Real</h2>
            <table>
                <thead>
                    <tr>
                        <th>ID Pedido</th>
                        <th>Destino</th>
                        <th>Motorista</th>
                        <th>Status</th>
                        <th>Ações</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>#8842</td>
                        <td>São Paulo, SP</td>
                        <td>Marcos Silva</td>
                        <td><span class="status em-transito">Em Trânsito</span></td>
                        <td><a href="#" class="btn-acao">Rastrear</a></td>
                    </tr>
                    <tr>
                        <td>#8839</td>
                        <td>Curitiba, PR</td>
                        <td>Ricardo Souza</td>
                        <td><span class="status concluido">Entregue</span></td>
                        <td><a href="#" class="btn-acao" style="background:#555;">Recibo</a></td>
                    </tr>
                </tbody>
            </table>
        </div>

        <a href="index.php" class="btn-voltar">← Voltar ao Início</a>
    </div>

</body>
</html>