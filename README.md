# Canal Sertanejo — Monitor de Hardware

![Windows](https://img.shields.io/badge/Windows-10%2F11-0078D6?style=flat-square&logo=windows)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)
![Licença](https://img.shields.io/badge/Licen%C3%A7a-MIT-green?style=flat-square)

Programa para **Windows** que monitora **todos os sensores do computador** em tempo real: temperaturas, rotações de ventoinhas, voltagens, clocks, cargas e potências da placa-mãe, CPU, GPU, RAM, SSD/HD, rede e bateria.

## ⬇️ Download (executável pronto)

Acesse a aba **[Releases](https://github.com/canalsertanejooficiial-beep/CanalSertanejoMonitor/releases)** deste repositório e baixe o arquivo mais recente:

- **`CanalSertanejoMonitor-v1.0.0-win-x64.zip`** — baixe, extraia e dê duplo clique em `CanalSertanejoMonitor.exe`

O programa é **portátil** (não precisa instalar nada) e funciona no **Windows 10/11 64 bits**. Ao abrir, o Windows pedirá permissão de **Administrador** — clique em **Sim** (necessário para ler os sensores da placa-mãe).

## O que ele monitora

Ao iniciar, o programa procura **automaticamente todos os sensores** da máquina:

| Componente | Sensores |
|---|---|
| **Placa-mãe** | Temperaturas, rotações das ventoinhas (RPM), voltagens (+12V, +5V, +3.3V, Vcore...), chip Super I/O |
| **CPU** | Temperatura por núcleo e pacote, clock, carga, potência |
| **GPU** | Temperatura, clock, carga, potência, ventoinha |
| **RAM** | Uso de memória |
| **SSD / HD** | Temperatura, espaço usado, leitura/escrita |
| **Rede** | Velocidade de download/upload |
| **Bateria** | Nível e estado (notebooks) |

## Recursos

- 🔍 **Detecção automática** de todos os sensores (placa-mãe, CPU, GPU, SSD...)
- 🌡️ Filtros rápidos: Temperaturas, Ventoinhas, Voltagens, CPU, GPU, SSD...
- 📈 **Gráfico ao vivo** do sensor selecionado
- ⏱️ Intervalo de atualização ajustável (0,5s a 10s) + pausar
- ⚠️ **Alertas** quando CPU/GPU ≥ 80 °C ou SSD ≥ 70 °C
- 📄 **Relatório completo** em `.txt` (salvar ou copiar) com todos os sensores encontrados

## Como usar

1. Baixe o `.zip` da página de Releases e extraia.
2. Dê duplo clique em `CanalSertanejoMonitor.exe` e aceite a elevação de Administrador.
3. Clique em um sensor na lista para ver o gráfico e os detalhes (valor atual, mínimo e máximo).
4. Use **"Salvar relatório (.txt)"** para gerar a lista completa de sensores do seu PC.

### Problemas comuns

- **Nenhum sensor encontrado:** feche outros monitores (HWiNFO, MSI Afterburner), reinicie o PC e execute como Administrador.
- **Ventoinha em 0 RPM:** nem toda placa-mãe expõe todos os conectores; verifique na BIOS se o controle está ativo.
- **Antivírus alertando:** o programa usa a biblioteca aberta LibreHardwareMonitor, que lê hardware em baixo nível — adicione o `.exe` como exceção confiável se necessário.

## Compilar a partir do código-fonte

Requisitos: [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) no Windows.

```powershell
git clone https://github.com/canalsertanejooficiial-beep/CanalSertanejoMonitor.git
cd CanalSertanejoMonitor
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o dist
```

O executável será gerado em `dist\CanalSertanejoMonitor.exe` (arquivo único, ~157 MB).

> 💡 Este repositório também tem um workflow do **GitHub Actions** (`.github/workflows/build-windows.yml`) que compila o `.exe` automaticamente em um runner Windows a cada push.

## Tecnologias

- C# / .NET 8 / Windows Forms
- [LibreHardwareMonitorLib](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor) (leitura de sensores de hardware)

## Licença

MIT — veja [LICENSE](LICENSE).

---

Feito para o **Canal Sertanejo Oficial** 🎸
