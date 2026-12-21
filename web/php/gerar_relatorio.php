<?php
session_start();

if (!isset($_SESSION['logado']) || $_SESSION['logado'] !== true || $_SESSION['tipo'] !== 'motorista') {
    header("Location: ../login.html?erro=nao_autorizado");
    exit;
}

require_once "config.php";
require_once(__DIR__ . "/dompdf/autoload.inc.php");
use Dompdf\Dompdf;

$id_motorista_logado = $_SESSION['usuario_id'];
$nome_motorista      = $_SESSION['nome'] ?? 'Motorista';

$sql = "SELECT data_agendada, origem, destino, local_retirada, valor_total, status_pedido 
        FROM pedidos_frete 
        WHERE id_motorista = ? 
        ORDER BY data_agendada DESC";

$res = sqlsrv_query($conn, $sql, array($id_motorista_logado));

$total_geral    = 0;
$total_corridas = 0;
$linhas_html    = '';

if ($res !== false) {
    while ($row = sqlsrv_fetch_array($res, SQLSRV_FETCH_ASSOC)) {
        $total_geral    += $row['valor_total'];
        $total_corridas++;

        $data    = $row['data_agendada'] instanceof DateTime ? $row['data_agendada']->format('d/m/Y') : '---';
        $origem  = htmlspecialchars($row['origem']);
        $destino = htmlspecialchars($row['destino']);
        $local   = htmlspecialchars($row['local_retirada'] ?? '---');
        $status  = htmlspecialchars($row['status_pedido'] ?? '---');
        $valor   = 'R$ ' . number_format($row['valor_total'], 2, ',', '.');

        $bg_status = match(strtolower($status)) {
            'concluido', 'concluído' => '#d1fae5',
            'cancelado'              => '#fee2e2',
            default                  => '#fef9c3'
        };
        $cor_status = match(strtolower($status)) {
            'concluido', 'concluído' => '#065f46',
            'cancelado'              => '#991b1b',
            default                  => '#854d0e'
        };

        $tr_bg = $total_corridas % 2 === 0 ? '#f8fafc' : '#ffffff';

        $linhas_html .= "
        <tr style='background:{$tr_bg};'>
            <td style='padding:10px 12px; font-size:12px; color:#64748b; border-bottom:1px solid #e2e8f0;'>{$data}</td>
            <td style='padding:10px 12px; font-size:12px; color:#1e293b; border-bottom:1px solid #e2e8f0;'>{$origem}</td>
            <td style='padding:10px 12px; font-size:12px; color:#1e293b; border-bottom:1px solid #e2e8f0;'>{$destino}</td>
            <td style='padding:10px 12px; font-size:12px; color:#475569; border-bottom:1px solid #e2e8f0;'>{$local}</td>
            <td style='padding:10px 12px; border-bottom:1px solid #e2e8f0;'>
                <span style='background:{$bg_status}; color:{$cor_status}; padding:3px 10px; border-radius:20px; font-size:11px; font-weight:600;'>{$status}</span>
            </td>
            <td style='padding:10px 12px; font-size:12px; font-weight:700; color:#0f172a; text-align:right; border-bottom:1px solid #e2e8f0;'>{$valor}</td>
        </tr>";
    }
}

if ($total_corridas === 0) {
    $linhas_html = "<tr><td colspan='6' style='text-align:center; padding:40px; color:#94a3b8; font-size:13px;'>Nenhum frete registrado.</td></tr>";
}

$total_fmt = 'R$ ' . number_format($total_geral, 2, ',', '.');
$data_geracao = date('d/m/Y H:i');

$html = <<<HTML
<!DOCTYPE html>
<html>
<head>
  <meta charset="UTF-8">
  <style>
    * { margin: 0; padding: 0; box-sizing: border-box; }
    body { font-family: DejaVu Sans, sans-serif; background: #fff; color: #1e293b; }

    /* Cabeçalho */
    .header {
      background: linear-gradient(135deg, #0a1628 0%, #0d2137 100%);
      padding: 28px 32px;
      border-bottom: 4px solid #FF6B00;
    }
    .header-top {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 6px;
    }
    .logo { font-size: 26px; font-weight: 700; color: #fff; letter-spacing: -1px; }
    .logo span { color: #FF6B00; }
    .data-geracao { font-size: 11px; color: #94a3b8; text-align: right; }
    .header-subtitle { font-size: 12px; color: #94a3b8; margin-top: 4px; }
    .motorista-nome { color: #FF6B00; font-weight: 600; }

    /* Cards de resumo */
    .resumo {
      display: flex;
      gap: 16px;
      padding: 20px 32px;
      background: #f8fafc;
      border-bottom: 1px solid #e2e8f0;
    }
    .card-resumo {
      flex: 1;
      background: #fff;
      border: 1px solid #e2e8f0;
      border-radius: 10px;
      padding: 16px 20px;
      text-align: center;
    }
    .card-resumo .label {
      font-size: 10px;
      text-transform: uppercase;
      letter-spacing: 1px;
      color: #94a3b8;
      margin-bottom: 6px;
    }
    .card-resumo .numero {
      font-size: 24px;
      font-weight: 700;
      color: #0f172a;
    }
    .card-resumo .numero.laranja { color: #FF6B00; }

    /* Tabela */
    .tabela-wrapper { padding: 24px 32px; }
    .tabela-titulo {
      font-size: 11px;
      text-transform: uppercase;
      letter-spacing: 1px;
      color: #94a3b8;
      margin-bottom: 12px;
      font-weight: 600;
    }
    table { width: 100%; border-collapse: collapse; border-radius: 8px; overflow: hidden; border: 1px solid #e2e8f0; }
    thead tr { background: #0a1628; }
    thead th {
      padding: 11px 12px;
      text-align: left;
      font-size: 11px;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.5px;
      color: #94a3b8;
    }
    thead th:last-child { text-align: right; }

    /* Rodapé da tabela */
    .rodape-tabela {
      padding: 14px 32px;
      background: #f8fafc;
      border-top: 2px solid #e2e8f0;
      text-align: right;
      font-size: 13px;
      color: #475569;
    }
    .rodape-tabela strong { color: #0f172a; font-size: 15px; }
    .rodape-tabela .total-laranja { color: #FF6B00; font-size: 17px; font-weight: 700; }

    /* Rodapé da página */
    .footer {
      padding: 16px 32px;
      text-align: center;
      font-size: 10px;
      color: #94a3b8;
      border-top: 1px solid #e2e8f0;
      margin-top: 8px;
    }
  </style>
</head>
<body>

  <div class="header">
    <div class="header-top">
      <div class="logo"><span>Deepz</span></div>
      <div class="data-geracao">Gerado em {$data_geracao}</div>
    </div>
    <div class="header-subtitle">
      Relatório de Fretes &nbsp;·&nbsp; Motorista: <span class="motorista-nome">{$nome_motorista}</span>
    </div>
  </div>

  <div class="resumo">
    <div class="card-resumo">
      <div class="label">Total de Pedidos</div>
      <div class="numero">{$total_corridas}</div>
    </div>
    <div class="card-resumo">
      <div class="label">Ganhos Acumulados</div>
      <div class="numero laranja">{$total_fmt}</div>
    </div>
  </div>

  <div class="tabela-wrapper">
    <div class="tabela-titulo">Histórico de Fretes</div>
    <table>
      <thead>
        <tr>
          <th>Data</th>
          <th>Origem</th>
          <th>Destino</th>
          <th>Local</th>
          <th>Status</th>
          <th style="text-align:right;">Valor</th>
        </tr>
      </thead>
      <tbody>
        {$linhas_html}
      </tbody>
    </table>
  </div>

  <div class="rodape-tabela">
    Total de pedidos: <strong>{$total_corridas}</strong>
    &nbsp;&nbsp;·&nbsp;&nbsp;
    Total acumulado: <span class="total-laranja">{$total_fmt}</span>
  </div>

  <div class="footer">
    Deepz Road &nbsp;·&nbsp; Documento gerado automaticamente &nbsp;·&nbsp; {$data_geracao}
  </div>

</body>
</html>
HTML;

$dompdf = new Dompdf();
$dompdf->loadHtml($html);
$dompdf->setPaper('A4', 'portrait');
$dompdf->render();
$dompdf->stream("relatorio_deepz_{$id_motorista_logado}.pdf", array("Attachment" => false));
?>