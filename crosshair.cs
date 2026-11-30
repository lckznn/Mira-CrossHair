using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Overlay de mira ultra-personalizavel (transparente, sempre no topo, click-through nativo com per-pixel alpha).
//
// Atalhos globais:
//   Insert           -> fecha o programa imediatamente (e limpo)
//   Ctrl+Alt+S       -> abre o painel de configuracoes (ou clique duplo na bandeja)
//   Ctrl+Alt+H       -> mostra / oculta a mira
//   Ctrl+Alt+Setas   -> ajuste fino da posicao (1 pixel por clique)
//
// As configuracoes sao salvas em crosshair.ini na mesma pasta do .exe.

public class Config
{
    public static Config Instancia;

    // Estilo e forma
    public int Estilo = 0;              // 0 cruz c/espaco, 1 cruz continua, 2 cruz em T, 3 ponto, 4 circulo, 5 circulo+cruz, 6 caixa, 7 diamante, 8 X diagonal, 9 chevron
    public int Tamanho = 8;             // comprimento geral (1-100)
    public int Espessura = 1;           // espessura dos tracos (1-25)
    public int Vao = 3;                 // vao central (0-50)
    public int Opacidade = 100;         // 10-100%
    public Color Cor = Color.Lime;

    // Comprimentos individuais dos bracos (0 = usa Tamanho global)
    public int TamanhoCima = 0;
    public int TamanhoBaixo = 0;
    public int TamanhoEsquerda = 0;
    public int TamanhoDireita = 0;

    // Contorno avancado
    public bool Contorno = true;
    public int OpacidadeContorno = 100;  // 0-100%
    public int EspessuraContorno = 1;    // 1-10 px
    public Color CorContorno = Color.Black;
    // Borrão do contorno: 0 = solido, 1-10 = intensidade do glow/borrão
    public int BorraoContorno = 0;       // 0-10

    // Ponto central avancado
    public bool PontoCentral = false;
    public int TamanhoPonto = 2;         // 1-30 px
    public int FormatoPonto = 0;         // 0 = Quadrado, 1 = Circulo
    public bool CorPropriaPonto = false;
    public Color CorPonto = Color.White;
    public int OpacidadePonto = 100;     // 10-100%
    public bool ContornoPonto = true;

    // Linhas ativas
    public bool LinhaCima = true;
    public bool LinhaBaixo = true;
    public bool LinhaEsquerda = true;
    public bool LinhaDireita = true;

    // Renderizacao
    public bool AntiAliasing = false;

    // Posicionamento
    public int OffX = 0;
    public int OffY = 0;

    // ----------------------------------------------------------------
    static string Caminho()
    {
        return Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "crosshair.ini");
    }

    public static int Lim(int v, int min, int max)
    {
        return v < min ? min : (v > max ? max : v);
    }

    static string S(int v) { return v.ToString(CultureInfo.InvariantCulture); }

    // Retorna o comprimento efetivo de cada braco
    public int TamEfetivoCima       { get { return TamanhoCima      > 0 ? TamanhoCima      : Tamanho; } }
    public int TamEfetivoBaixo      { get { return TamanhoBaixo     > 0 ? TamanhoBaixo     : Tamanho; } }
    public int TamEfetivoEsquerda   { get { return TamanhoEsquerda  > 0 ? TamanhoEsquerda  : Tamanho; } }
    public int TamEfetivoDireita    { get { return TamanhoDireita   > 0 ? TamanhoDireita   : Tamanho; } }
    // Maior braco — usado para calcular tamanho da janela
    public int TamanhoMaximo        { get { return Math.Max(Math.Max(TamEfetivoCima, TamEfetivoBaixo), Math.Max(TamEfetivoEsquerda, TamEfetivoDireita)); } }

    public void Validar()
    {
        Estilo = Lim(Estilo, 0, 9);
        Tamanho = Lim(Tamanho, 1, 100);
        Espessura = Lim(Espessura, 1, 25);
        Vao = Lim(Vao, 0, 50);
        Opacidade = Lim(Opacidade, 10, 100);

        TamanhoCima      = Lim(TamanhoCima,      0, 100);
        TamanhoBaixo     = Lim(TamanhoBaixo,     0, 100);
        TamanhoEsquerda  = Lim(TamanhoEsquerda,  0, 100);
        TamanhoDireita   = Lim(TamanhoDireita,   0, 100);

        OpacidadeContorno = Lim(OpacidadeContorno, 0, 100);
        EspessuraContorno = Lim(EspessuraContorno, 1, 10);
        BorraoContorno    = Lim(BorraoContorno, 0, 10);

        TamanhoPonto  = Lim(TamanhoPonto, 1, 30);
        FormatoPonto  = Lim(FormatoPonto, 0, 1);
        OpacidadePonto = Lim(OpacidadePonto, 10, 100);

        OffX = Lim(OffX, -500, 500);
        OffY = Lim(OffY, -500, 500);

        Cor          = Color.FromArgb(255, Cor.R, Cor.G, Cor.B);
        CorContorno  = Color.FromArgb(255, CorContorno.R, CorContorno.G, CorContorno.B);
        CorPonto     = Color.FromArgb(255, CorPonto.R, CorPonto.G, CorPonto.B);
    }

    public void CopiarDe(Config o)
    {
        Estilo = o.Estilo; Tamanho = o.Tamanho; Espessura = o.Espessura; Vao = o.Vao;
        Opacidade = o.Opacidade; Cor = o.Cor;

        TamanhoCima = o.TamanhoCima; TamanhoBaixo = o.TamanhoBaixo;
        TamanhoEsquerda = o.TamanhoEsquerda; TamanhoDireita = o.TamanhoDireita;

        Contorno = o.Contorno; OpacidadeContorno = o.OpacidadeContorno;
        EspessuraContorno = o.EspessuraContorno; CorContorno = o.CorContorno;
        BorraoContorno = o.BorraoContorno;

        PontoCentral = o.PontoCentral; TamanhoPonto = o.TamanhoPonto;
        FormatoPonto = o.FormatoPonto; CorPropriaPonto = o.CorPropriaPonto;
        CorPonto = o.CorPonto; OpacidadePonto = o.OpacidadePonto; ContornoPonto = o.ContornoPonto;

        LinhaCima = o.LinhaCima; LinhaBaixo = o.LinhaBaixo;
        LinhaEsquerda = o.LinhaEsquerda; LinhaDireita = o.LinhaDireita;

        AntiAliasing = o.AntiAliasing;
        OffX = o.OffX; OffY = o.OffY;
    }

    public static Config Carregar()
    {
        Config c = new Config();
        try
        {
            string cam = Caminho();
            if (File.Exists(cam))
            {
                foreach (string linha in File.ReadAllLines(cam))
                {
                    int i = linha.IndexOf('=');
                    if (i < 0) continue;
                    string k = linha.Substring(0, i).Trim().ToLowerInvariant();
                    string v = linha.Substring(i + 1).Trim();
                    int n;

                    if      (k == "cor")            c.Cor           = LerCor(v, c.Cor);
                    else if (k == "corcontorno")     c.CorContorno   = LerCor(v, c.CorContorno);
                    else if (k == "corponto")        c.CorPonto      = LerCor(v, c.CorPonto);
                    else if (k == "contorno")        c.Contorno      = (v == "1");
                    else if (k == "pontocentral")    c.PontoCentral  = (v == "1");
                    else if (k == "corpropriadoponto") c.CorPropriaPonto = (v == "1");
                    else if (k == "contornoponto")   c.ContornoPonto = (v == "1");
                    else if (k == "linhacima")       c.LinhaCima     = (v == "1");
                    else if (k == "linhabaixo")      c.LinhaBaixo    = (v == "1");
                    else if (k == "linhaesquerda")   c.LinhaEsquerda = (v == "1");
                    else if (k == "linhadireita")    c.LinhaDireita  = (v == "1");
                    else if (k == "antialiasing")    c.AntiAliasing  = (v == "1");
                    else if (int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out n))
                    {
                        if      (k == "estilo")            c.Estilo            = n;
                        else if (k == "tamanho")           c.Tamanho           = n;
                        else if (k == "espessura")         c.Espessura         = n;
                        else if (k == "vao")               c.Vao               = n;
                        else if (k == "opacidade")         c.Opacidade         = n;
                        else if (k == "tamanhocima")       c.TamanhoCima       = n;
                        else if (k == "tamanhobaixo")      c.TamanhoBaixo      = n;
                        else if (k == "tamanhoesquerda")   c.TamanhoEsquerda   = n;
                        else if (k == "tamanhoDireita")    c.TamanhoDireita    = n;
                        else if (k == "tamanhoDireita".ToLowerInvariant()) c.TamanhoDireita = n;
                        else if (k == "tamanhoDireita2")   { }
                        else if (k == "opacidadecontorno") c.OpacidadeContorno = n;
                        else if (k == "espessuracontorno") c.EspessuraContorno = n;
                        else if (k == "borraocontorno")    c.BorraoContorno    = n;
                        else if (k == "tamanhoponto")      c.TamanhoPonto      = n;
                        else if (k == "formatoponto")      c.FormatoPonto      = n;
                        else if (k == "opacidadeponto")    c.OpacidadePonto    = n;
                        else if (k == "offx")              c.OffX              = n;
                        else if (k == "offy")              c.OffY              = n;
                    }
                }
            }
        }
        catch { }
        c.Validar();
        Instancia = c;
        return c;
    }

    static Color LerCor(string s, Color padrao)
    {
        string[] p = s.Split(',');
        int r, g, b;
        if (p.Length == 3 && int.TryParse(p[0], out r) && int.TryParse(p[1], out g) && int.TryParse(p[2], out b))
            return Color.FromArgb(Lim(r, 0, 255), Lim(g, 0, 255), Lim(b, 0, 255));
        return padrao;
    }

    public void Salvar()
    {
        try
        {
            Validar();
            File.WriteAllLines(Caminho(), new string[] {
                "estilo="            + S(Estilo),
                "tamanho="           + S(Tamanho),
                "espessura="         + S(Espessura),
                "vao="               + S(Vao),
                "opacidade="         + S(Opacidade),
                "cor="               + S(Cor.R) + "," + S(Cor.G) + "," + S(Cor.B),
                "tamanhocima="       + S(TamanhoCima),
                "tamanhobaixo="      + S(TamanhoBaixo),
                "tamanhoesquerda="   + S(TamanhoEsquerda),
                "tamanhoDireita="    + S(TamanhoDireita),
                "contorno="          + (Contorno ? "1" : "0"),
                "opacidadecontorno=" + S(OpacidadeContorno),
                "espessuracontorno=" + S(EspessuraContorno),
                "borraocontorno="    + S(BorraoContorno),
                "corcontorno="       + S(CorContorno.R) + "," + S(CorContorno.G) + "," + S(CorContorno.B),
                "pontocentral="      + (PontoCentral ? "1" : "0"),
                "tamanhoponto="      + S(TamanhoPonto),
                "formatoponto="      + S(FormatoPonto),
                "corpropriadoponto=" + (CorPropriaPonto ? "1" : "0"),
                "corponto="          + S(CorPonto.R) + "," + S(CorPonto.G) + "," + S(CorPonto.B),
                "opacidadeponto="    + S(OpacidadePonto),
                "contornoponto="     + (ContornoPonto ? "1" : "0"),
                "linhacima="         + (LinhaCima ? "1" : "0"),
                "linhabaixo="        + (LinhaBaixo ? "1" : "0"),
                "linhaesquerda="     + (LinhaEsquerda ? "1" : "0"),
                "linhadireita="      + (LinhaDireita ? "1" : "0"),
                "antialiasing="      + (AntiAliasing ? "1" : "0"),
                "offx="              + S(OffX),
                "offy="              + S(OffY)
            });
        }
        catch { }
    }

    public void AplicarPreset(int id)
    {
        // Zera bracos individuais ao aplicar preset
        TamanhoCima = TamanhoBaixo = TamanhoEsquerda = TamanhoDireita = 0;
        switch (id)
        {
            case 0: // Micro Ponto 1px
                Estilo = 3; Tamanho = 1; TamanhoPonto = 1; FormatoPonto = 0;
                Espessura = 1; Vao = 0;
                Contorno = true; OpacidadeContorno = 100; EspessuraContorno = 1; BorraoContorno = 0;
                Cor = Color.Lime; CorContorno = Color.Black;
                PontoCentral = true; AntiAliasing = false;
                break;
            case 1: // Ponto CS 3px
                Estilo = 3; Tamanho = 3; TamanhoPonto = 3; FormatoPonto = 1;
                Espessura = 1; Vao = 0;
                Contorno = true; OpacidadeContorno = 100; EspessuraContorno = 1; BorraoContorno = 3;
                Cor = Color.Cyan; CorContorno = Color.Black;
                PontoCentral = true; AntiAliasing = true;
                break;
            case 2: // Cruz CS2 / Valorant
                Estilo = 0; Tamanho = 4; Espessura = 1; Vao = 2;
                Contorno = true; OpacidadeContorno = 100; EspessuraContorno = 1; BorraoContorno = 0;
                PontoCentral = false; TamanhoPonto = 1;
                Cor = Color.Lime; CorContorno = Color.Black;
                AntiAliasing = false;
                LinhaCima = LinhaBaixo = LinhaEsquerda = LinhaDireita = true;
                break;
            case 3: // Cruz Aberta com Ponto
                Estilo = 0; Tamanho = 6; Espessura = 2; Vao = 4;
                Contorno = true; OpacidadeContorno = 80; EspessuraContorno = 1; BorraoContorno = 2;
                PontoCentral = true; TamanhoPonto = 2; FormatoPonto = 0;
                Cor = Color.Red; CorContorno = Color.Black;
                AntiAliasing = false;
                LinhaCima = LinhaBaixo = LinhaEsquerda = LinhaDireita = true;
                break;
            case 4: // Mira em T
                Estilo = 2; Tamanho = 5; Espessura = 1; Vao = 2;
                Contorno = true; OpacidadeContorno = 100; EspessuraContorno = 1; BorraoContorno = 0;
                PontoCentral = false;
                Cor = Color.Yellow; CorContorno = Color.Black;
                AntiAliasing = false;
                LinhaCima = false; LinhaBaixo = LinhaEsquerda = LinhaDireita = true;
                break;
            case 5: // Circulo Tatico com Glow
                Estilo = 4; Tamanho = 8; Espessura = 1; Vao = 0;
                Contorno = true; OpacidadeContorno = 90; EspessuraContorno = 2; BorraoContorno = 5;
                PontoCentral = true; TamanhoPonto = 2; FormatoPonto = 1;
                Cor = Color.DeepPink; CorContorno = Color.Black;
                AntiAliasing = true;
                break;
            case 6: // Circulo + Cruz
                Estilo = 5; Tamanho = 7; Espessura = 1; Vao = 3;
                Contorno = true; OpacidadeContorno = 100; EspessuraContorno = 1; BorraoContorno = 3;
                PontoCentral = true; TamanhoPonto = 2;
                Cor = Color.White; CorContorno = Color.Black;
                AntiAliasing = true;
                LinhaCima = LinhaBaixo = LinhaEsquerda = LinhaDireita = true;
                break;
            case 7: // Caixa
                Estilo = 6; Tamanho = 5; Espessura = 1; Vao = 2;
                Contorno = true; OpacidadeContorno = 100; EspessuraContorno = 1; BorraoContorno = 0;
                PontoCentral = true; TamanhoPonto = 1;
                Cor = Color.Cyan; CorContorno = Color.Black;
                AntiAliasing = false;
                break;
        }
        Validar();
    }

    // ================================================================
    // DESENHO DA MIRA (chamado tanto no overlay quanto no preview)
    // ================================================================
    public static void DesenharMira(Graphics g, int cx, int cy, Config c)
    {
        g.SmoothingMode = c.AntiAliasing ? SmoothingMode.AntiAlias : SmoothingMode.None;
        g.PixelOffsetMode = c.AntiAliasing ? PixelOffsetMode.HighQuality : PixelOffsetMode.None;

        int t = c.Espessura;
        int ot = c.EspessuraContorno;

        int aMain = Lim((int)(c.Opacidade * 2.55f), 0, 255);
        Color corMain = Color.FromArgb(aMain, c.Cor);

        int aOut = Lim((int)(c.OpacidadeContorno * 2.55f * (c.Opacidade / 100.0f)), 0, 255);
        Color corOut = Color.FromArgb(aOut, c.CorContorno);

        Color corPontoBase = c.CorPropriaPonto ? c.CorPonto : c.Cor;
        int aPonto = Lim((int)(c.OpacidadePonto * 2.55f * (c.Opacidade / 100.0f)), 0, 255);
        Color corPonto = Color.FromArgb(aPonto, corPontoBase);

        bool temContorno = c.Contorno && c.OpacidadeContorno > 0 && ot > 0;

        // PASSO 1: BORRÃO DO CONTORNO (glow, camadas multiplas com alpha decrescente)
        if (temContorno && c.BorraoContorno > 0)
        {
            int passos = c.BorraoContorno * 2 + 1; // ex: borrao=5 -> 11 camadas
            SmoothingMode smOld = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            for (int step = passos; step >= 1; step--)
            {
                // Alpha cai progressivamente do centro para fora
                float frac = (float)step / passos;
                int stepAlpha = Lim((int)(aOut * frac * frac * 0.65f), 0, 255);
                if (stepAlpha < 2) continue;

                int growStep = step + ot;
                Color corGlow = Color.FromArgb(stepAlpha, c.CorContorno);
                using (SolidBrush bGlow = new SolidBrush(corGlow))
                using (Pen pGlow = new Pen(bGlow, t + 2 * growStep))
                {
                    DesenharForma(g, cx, cy, c, bGlow, pGlow, growStep);
                }
            }
            g.SmoothingMode = smOld;
        }

        // PASSO 2: CONTORNO SOLIDO (borda nítida por cima do glow)
        if (temContorno)
        {
            using (SolidBrush bOut = new SolidBrush(corOut))
            using (Pen pOut = new Pen(bOut, t + 2 * ot))
            {
                DesenharForma(g, cx, cy, c, bOut, pOut, ot);
            }
        }

        // PASSO 3: CORPO PRINCIPAL DA MIRA
        using (SolidBrush bMain = new SolidBrush(corMain))
        using (Pen pMain = new Pen(bMain, t))
        {
            DesenharForma(g, cx, cy, c, bMain, pMain, 0);
        }

        // PASSO 4: PONTO CENTRAL
        if (c.PontoCentral || c.Estilo == 3)
        {
            int ds = (c.Estilo == 3) ? c.Tamanho : c.TamanhoPonto;
            if (ds < 1) ds = 1;
            int px = cx - ds / 2;
            int py = cy - ds / 2;

            // Borrão do ponto
            if (temContorno && c.ContornoPonto && c.BorraoContorno > 0)
            {
                int passos = c.BorraoContorno + 1;
                for (int step = passos; step >= 1; step--)
                {
                    float frac = (float)step / passos;
                    int stepAlpha = Lim((int)(aOut * frac * frac * 0.5f), 0, 255);
                    if (stepAlpha < 2) continue;
                    int gs = step;
                    Color corGP = Color.FromArgb(stepAlpha, c.CorContorno);
                    using (SolidBrush bGP = new SolidBrush(corGP))
                    {
                        if (c.FormatoPonto == 0 || ds <= 2)
                            g.FillRectangle(bGP, px - gs, py - gs, ds + 2 * gs, ds + 2 * gs);
                        else
                            g.FillEllipse(bGP, px - gs, py - gs, ds + 2 * gs, ds + 2 * gs);
                    }
                }
            }

            // Contorno solido do ponto
            if (temContorno && c.ContornoPonto)
            {
                using (SolidBrush bOut = new SolidBrush(corOut))
                {
                    if (c.FormatoPonto == 0 || ds <= 2)
                        g.FillRectangle(bOut, px - ot, py - ot, ds + 2 * ot, ds + 2 * ot);
                    else
                        g.FillEllipse(bOut, px - ot, py - ot, ds + 2 * ot, ds + 2 * ot);
                }
            }

            // Ponto principal
            using (SolidBrush bPonto = new SolidBrush(corPonto))
            {
                if (c.FormatoPonto == 0 || ds <= 2)
                    g.FillRectangle(bPonto, px, py, ds, ds);
                else
                    g.FillEllipse(bPonto, px, py, ds, ds);
            }
        }
    }

    // Desenha a forma usando os comprimentos individuais dos bracos
    static void DesenharForma(Graphics g, int cx, int cy, Config c, SolidBrush b, Pen p, int grow)
    {
        int t = c.Espessura;
        int h = t / 2;
        int v = c.Vao;

        // Comprimentos individuais
        int nCima      = c.TamEfetivoCima;
        int nBaixo     = c.TamEfetivoBaixo;
        int nEsq       = c.TamEfetivoEsquerda;
        int nDir       = c.TamEfetivoDireita;
        int nMax       = c.TamanhoMaximo;
        int r          = nMax + v; // raio para formas fechadas (circulo, caixa, etc.)

        switch (c.Estilo)
        {
            case 0: // Cruz com vao
            case 2: // Cruz em T
                if (c.LinhaEsquerda && nEsq > 0) Rect(g, b, cx - v - nEsq, cy - h, nEsq, t, grow);
                if (c.LinhaDireita  && nDir > 0) Rect(g, b, cx + v + (t % 2 == 0 ? 0 : 1), cy - h, nDir, t, grow);
                if (c.LinhaBaixo   && nBaixo > 0) Rect(g, b, cx - h, cy + v + (t % 2 == 0 ? 0 : 1), t, nBaixo, grow);
                if (c.Estilo == 0 && c.LinhaCima && nCima > 0) Rect(g, b, cx - h, cy - v - nCima, t, nCima, grow);
                break;

            case 1: // Cruz continua
                if (c.LinhaEsquerda && c.LinhaDireita && nEsq > 0 && nDir > 0)
                    Rect(g, b, cx - nEsq, cy - h, nEsq + nDir + (t % 2 == 0 ? 0 : 1), t, grow);
                else
                {
                    if (c.LinhaEsquerda && nEsq > 0) Rect(g, b, cx - nEsq, cy - h, nEsq, t, grow);
                    if (c.LinhaDireita  && nDir > 0) Rect(g, b, cx, cy - h, nDir + (t % 2 == 0 ? 0 : 1), t, grow);
                }
                if (c.LinhaCima && c.LinhaBaixo && nCima > 0 && nBaixo > 0)
                    Rect(g, b, cx - h, cy - nCima, t, nCima + nBaixo + (t % 2 == 0 ? 0 : 1), grow);
                else
                {
                    if (c.LinhaCima  && nCima > 0)  Rect(g, b, cx - h, cy - nCima, t, nCima, grow);
                    if (c.LinhaBaixo && nBaixo > 0) Rect(g, b, cx - h, cy, t, nBaixo + (t % 2 == 0 ? 0 : 1), grow);
                }
                break;

            case 3: // Ponto unico (desenhado no passo 4)
                break;

            case 4: // Circulo vazado
                g.DrawEllipse(p, cx - r, cy - r, 2 * r, 2 * r);
                break;

            case 5: // Circulo com Cruz
                g.DrawEllipse(p, cx - r, cy - r, 2 * r, 2 * r);
                if (c.LinhaEsquerda && nEsq > 0) Rect(g, b, cx - v - nEsq, cy - h, nEsq, t, grow);
                if (c.LinhaDireita  && nDir > 0) Rect(g, b, cx + v + (t % 2 == 0 ? 0 : 1), cy - h, nDir, t, grow);
                if (c.LinhaBaixo   && nBaixo > 0) Rect(g, b, cx - h, cy + v + (t % 2 == 0 ? 0 : 1), t, nBaixo, grow);
                if (c.LinhaCima    && nCima > 0) Rect(g, b, cx - h, cy - v - nCima, t, nCima, grow);
                break;

            case 6: // Caixa vazada
                g.DrawRectangle(p, cx - r, cy - r, 2 * r, 2 * r);
                break;

            case 7: // Losango / Diamante
                Point[] pts = new Point[] {
                    new Point(cx, cy - r), new Point(cx + r, cy),
                    new Point(cx, cy + r), new Point(cx - r, cy)
                };
                g.DrawPolygon(p, pts);
                break;

            case 8: // X Diagonal
                g.DrawLine(p, cx - r, cy - r, cx - v, cy - v);
                g.DrawLine(p, cx + v, cy + v, cx + r, cy + r);
                g.DrawLine(p, cx + r, cy - r, cx + v, cy - v);
                g.DrawLine(p, cx - v, cy + v, cx - r, cy + r);
                break;

            case 9: // Chevron
                Point[] chev = new Point[] {
                    new Point(cx - nMax, cy - v + nMax),
                    new Point(cx, cy - v),
                    new Point(cx + nMax, cy - v + nMax)
                };
                g.DrawLines(p, chev);
                break;
        }
    }

    static void Rect(Graphics g, SolidBrush b, int x, int y, int w, int h, int grow)
    {
        g.FillRectangle(b, x - grow, y - grow, w + 2 * grow, h + 2 * grow);
    }
}

// ====================================================================
// FORM PRINCIPAL (overlay transparente, click-through, sempre no topo)
// ====================================================================
public class Crosshair : Form
{
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mod, uint vk);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint flags);

    [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
    static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref Point pptDst, ref Size psize, IntPtr hdcSrc, ref Point pptSrc, uint crKey, [In] ref BLENDFUNCTION pblend, uint dwFlags);

    [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr hWnd);
    [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
    [DllImport("gdi32.dll", SetLastError = true)] static extern IntPtr CreateCompatibleDC(IntPtr hDC);
    [DllImport("gdi32.dll", SetLastError = true)] static extern bool DeleteDC(IntPtr hdc);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);
    [DllImport("gdi32.dll", SetLastError = true)] static extern bool DeleteObject(IntPtr hObject);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    static extern IntPtr GetModuleHandle(string lpModuleName);

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct BLENDFUNCTION
    {
        public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat;
    }

    delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

    static Crosshair instancia;
    static LowLevelKeyboardProc hookProc;
    static IntPtr hookId = IntPtr.Zero;

    Config cfg;
    Painel painel;
    NotifyIcon tray;
    bool mostrar = true;
    int tam = 81;

    [STAThread]
    static void Main()
    {
        try
        {
            int meuPid = Process.GetCurrentProcess().Id;
            string meuNome = Process.GetCurrentProcess().ProcessName;
            foreach (Process p in Process.GetProcessesByName(meuNome))
                if (p.Id != meuPid) { try { p.Kill(); } catch { } }
        }
        catch { }

        SetProcessDPIAware();
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Crosshair());
    }

    public Crosshair()
    {
        instancia = this;
        cfg = Config.Carregar();

        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.None;
        TopMost = true;

        tray = new NotifyIcon();
        tray.Icon = SystemIcons.Application;
        tray.Text = "Mira (Insert: fechar  |  Ctrl+Alt+S: menu)";
        ContextMenu menu = new ContextMenu();
        menu.MenuItems.Add("Configurações (Ctrl+Alt+S)", delegate { AbrirPainel(); });
        menu.MenuItems.Add("Mostrar / ocultar (Ctrl+Alt+H)", delegate { AlternarMira(); });
        menu.MenuItems.Add("Centralizar na tela", delegate { cfg.OffX = 0; cfg.OffY = 0; Aplicar(); });
        menu.MenuItems.Add("-");
        menu.MenuItems.Add("Sair (Insert)", delegate { Encerrar(); });
        tray.ContextMenu = menu;
        tray.DoubleClick += delegate { AbrirPainel(); };
        tray.Visible = true;

        InstalarHookTeclado();
        Aplicar();

        Timer t = new Timer();
        t.Interval = 1000;
        t.Tick += delegate { SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, 0x13); };
        t.Start();
    }

    void InstalarHookTeclado()
    {
        try
        {
            hookProc = HookTecladoCallback;
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                hookId = SetWindowsHookEx(13, hookProc, GetModuleHandle(curModule.ModuleName), 0);
            }
        }
        catch { }
    }

    static IntPtr HookTecladoCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            int msg = wParam.ToInt32();
            if (msg == 0x0100 || msg == 0x0104) // WM_KEYDOWN / WM_SYSKEYDOWN
            {
                int vkCode = Marshal.ReadInt32(lParam);
                if (vkCode == 0x2D) // VK_INSERT
                {
                    Encerrar();
                    return (IntPtr)1;
                }
            }
        }
        return CallNextHookEx(hookId, nCode, wParam, lParam);
    }

    public static void Encerrar()
    {
        try { if (Config.Instancia != null) Config.Instancia.Salvar(); } catch { }
        try { if (hookId != IntPtr.Zero) { UnhookWindowsHookEx(hookId); hookId = IntPtr.Zero; } } catch { }
        try { if (instancia != null && instancia.tray != null) { instancia.tray.Visible = false; instancia.tray.Dispose(); } } catch { }
        try { Application.Exit(); } catch { }
        Environment.Exit(0);
    }

    public void Aplicar()
    {
        cfg.Validar();

        // Calcula tamanho da janela considerando bracos individuais e borrão
        int maxBraco = cfg.TamanhoMaximo;
        int maxExt = Math.Max(maxBraco + cfg.Vao, cfg.TamanhoPonto);
        maxExt = Math.Max(maxExt, 40);
        int glowExtra = cfg.BorraoContorno * 2 + 4;
        int ext = maxExt + cfg.Espessura + cfg.EspessuraContorno * 2 + glowExtra + 10;
        tam = ext * 2 + 1; // impar: pixel central exato

        Rectangle b = Screen.PrimaryScreen.Bounds;
        int x = b.X + b.Width  / 2 - tam / 2 + cfg.OffX;
        int y = b.Y + b.Height / 2 - tam / 2 + cfg.OffY;

        using (Bitmap bmp = new Bitmap(tam, tam, PixelFormat.Format32bppArgb))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(0, 0, 0, 0));
                Config.DesenharMira(g, tam / 2, tam / 2, cfg);
            }
            Renderizar(x, y, tam, bmp);
        }

        if (painel != null && !painel.IsDisposed) painel.Sincronizar();
    }

    void Renderizar(int x, int y, int tamJanela, Bitmap bmp)
    {
        // Premultiplicar alpha para UpdateLayeredWindow
        BitmapData data = bmp.LockBits(new Rectangle(0, 0, tamJanela, tamJanela), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        byte[] pixels = new byte[data.Stride * tamJanela];
        Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
        for (int i = 0; i < pixels.Length; i += 4)
        {
            byte a = pixels[i + 3];
            if (a > 0 && a < 255)
            {
                pixels[i]     = (byte)((pixels[i]     * a) / 255);
                pixels[i + 1] = (byte)((pixels[i + 1] * a) / 255);
                pixels[i + 2] = (byte)((pixels[i + 2] * a) / 255);
            }
        }
        Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
        bmp.UnlockBits(data);

        IntPtr screenDc = GetDC(IntPtr.Zero);
        IntPtr memDc    = CreateCompatibleDC(screenDc);
        IntPtr hBmp     = bmp.GetHbitmap(Color.FromArgb(0));
        IntPtr oldBmp   = SelectObject(memDc, hBmp);

        Point ptDst = new Point(x, y);
        Size  size  = new Size(tamJanela, tamJanela);
        Point ptSrc = new Point(0, 0);
        BLENDFUNCTION blend = new BLENDFUNCTION();
        blend.BlendOp = 0; blend.BlendFlags = 0;
        blend.SourceConstantAlpha = mostrar ? (byte)255 : (byte)0;
        blend.AlphaFormat = 1; // AC_SRC_ALPHA

        UpdateLayeredWindow(Handle, screenDc, ref ptDst, ref size, memDc, ref ptSrc, 0, ref blend, 2);

        SelectObject(memDc, oldBmp);
        DeleteObject(hBmp);
        DeleteDC(memDc);
        ReleaseDC(IntPtr.Zero, screenDc);
    }

    public void AbrirPainel()
    {
        if (painel == null || painel.IsDisposed) painel = new Painel(this, cfg);
        painel.Sincronizar();
        painel.Show();
        painel.Activate();
    }

    void AlternarPainel()
    {
        if (painel != null && !painel.IsDisposed && painel.Visible)
        { cfg.Salvar(); painel.Hide(); }
        else AbrirPainel();
    }

    void AlternarMira() { mostrar = !mostrar; Aplicar(); }

    protected override bool ShowWithoutActivation { get { return true; } }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            cp.ExStyle |= 0x80000 | 0x20 | 0x80 | 0x08000000;
            return cp;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        uint m = 1 | 2;
        RegisterHotKey(Handle, 1, m, 0x25);
        RegisterHotKey(Handle, 2, m, 0x26);
        RegisterHotKey(Handle, 3, m, 0x27);
        RegisterHotKey(Handle, 4, m, 0x28);
        RegisterHotKey(Handle, 5, 0, 0x2D); // Insert
        RegisterHotKey(Handle, 6, m, 0x53); // S
        RegisterHotKey(Handle, 7, m, 0x48); // H
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        for (int i = 1; i <= 7; i++) UnregisterHotKey(Handle, i);
        base.OnHandleDestroyed(e);
    }

    protected override void OnFormClosing(FormClosingEventArgs e) { Encerrar(); base.OnFormClosing(e); }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x0312)
        {
            switch (m.WParam.ToInt32())
            {
                case 1: cfg.OffX--; Aplicar(); break;
                case 2: cfg.OffY--; Aplicar(); break;
                case 3: cfg.OffX++; Aplicar(); break;
                case 4: cfg.OffY++; Aplicar(); break;
                case 5: Encerrar(); return;
                case 6: AlternarPainel(); break;
                case 7: AlternarMira(); break;
            }
        }
        base.WndProc(ref m);
    }
}

// ====================================================================
// PAINEL DE CONFIGURAÇÕES (com abas, preview em tempo real)
// ====================================================================
public class Painel : Form
{
    Crosshair dono;
    Config cfg;
    bool carregando = true;

    PictureBox picPreview;
    TabControl tabControl;

    // Aba 1: Mira Geral
    ComboBox cbEstilo;
    TrackBar tbTam, tbEsp, tbVao;
    Label lbTam, lbEsp, lbVao;
    CheckBox ckCima, ckBaixo, ckEsq, ckDir;
    CheckBox ckAntiAlias;

    // Aba 2: Bracos Individuais
    CheckBox ckBracosIndividuais;
    TrackBar tbTamCima, tbTamBaixo, tbTamEsq, tbTamDir;
    Label lbTamCima, lbTamBaixo, lbTamEsq, lbTamDir;

    // Aba 3: Ponto Central
    CheckBox ckPonto;
    TrackBar tbTamPonto, tbOpPonto;
    Label lbTamPonto, lbOpPonto;
    ComboBox cbFormatoPonto;
    CheckBox ckCorPropriaPonto;
    Panel prevCorPonto;
    Button btnCorPonto;
    CheckBox ckContornoPonto;

    // Aba 4: Contorno
    CheckBox ckContorno;
    TrackBar tbOpContorno, tbEspContorno, tbBorraoContorno;
    Label lbOpContorno, lbEspContorno, lbBorraoContorno;
    Panel prevCorContorno;
    Button btnCorContorno;

    // Aba 5: Cores & Opacidade
    TrackBar tbOp;
    Label lbOp;
    Panel prevCor;
    Button btnCor;

    // Aba 6: Posicao & Presets
    NumericUpDown nudX, nudY;

    public Painel(Crosshair dono, Config cfg)
    {
        this.dono = dono;
        this.cfg  = cfg;

        SuspendLayout();
        KeyPreview = true;
        Text = "Configurações da Mira  –  Insert fecha o app";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        TopMost = true;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(490, 640);
        BackColor = Color.FromArgb(240, 240, 240);

        // ---- PREVIEW ----
        picPreview = new PictureBox();
        picPreview.Left = 12; picPreview.Top = 10; picPreview.Width = 466; picPreview.Height = 110;
        picPreview.BackColor = Color.FromArgb(24, 24, 24);
        picPreview.BorderStyle = BorderStyle.FixedSingle;
        picPreview.Paint += DesenharPreview;
        Controls.Add(picPreview);

        // ---- TABS ----
        tabControl = new TabControl();
        tabControl.Left = 12; tabControl.Top = 128; tabControl.Width = 466; tabControl.Height = 460;
        Controls.Add(tabControl);

        TabPage tabMira    = new TabPage("Mira");
        TabPage tabBracos  = new TabPage("Braços");
        TabPage tabPonto   = new TabPage("Ponto");
        TabPage tabCont    = new TabPage("Contorno");
        TabPage tabCores   = new TabPage("Cores");
        TabPage tabPos     = new TabPage("Posição");

        tabControl.TabPages.Add(tabMira);
        tabControl.TabPages.Add(tabBracos);
        tabControl.TabPages.Add(tabPonto);
        tabControl.TabPages.Add(tabCont);
        tabControl.TabPages.Add(tabCores);
        tabControl.TabPages.Add(tabPos);

        // ===========================================================
        // ABA 1: MIRA GERAL
        // ===========================================================
        AddLabel(tabMira, "Estilo:", 15, 18, 80);
        cbEstilo = new ComboBox();
        cbEstilo.DropDownStyle = ComboBoxStyle.DropDownList;
        cbEstilo.Items.AddRange(new object[] {
            "0 – Cruz com espaço (Clássica)",
            "1 – Cruz contínua (Sem vão)",
            "2 – Cruz em T (Sem topo)",
            "3 – Ponto único",
            "4 – Círculo vazado",
            "5 – Círculo com Cruz",
            "6 – Caixa / Quadrado vazado",
            "7 – Losango / Diamante",
            "8 – Cruz em X (Diagonal)",
            "9 – Chevron (Seta tática)"
        });
        cbEstilo.Left = 100; cbEstilo.Top = 14; cbEstilo.Width = 330;
        cbEstilo.SelectedIndexChanged += Mudou;
        tabMira.Controls.Add(cbEstilo);

        tbTam = AddSlider(tabMira, "Tamanho/Raio", 54, 1, 100, out lbTam);
        tbEsp = AddSlider(tabMira, "Espessura",    94, 1, 25,  out lbEsp);
        tbVao = AddSlider(tabMira, "Vão central",  134, 0, 50, out lbVao);

        GroupBox gbLinhas = new GroupBox();
        gbLinhas.Text = "Braços visíveis"; gbLinhas.Left = 15; gbLinhas.Top = 180; gbLinhas.Width = 420; gbLinhas.Height = 54;
        tabMira.Controls.Add(gbLinhas);
        ckCima  = AddCheck(gbLinhas, "▲ Cima",      12, 22, 90);
        ckBaixo = AddCheck(gbLinhas, "▼ Baixo",    110, 22, 90);
        ckEsq   = AddCheck(gbLinhas, "◄ Esquerda", 208, 22, 100);
        ckDir   = AddCheck(gbLinhas, "► Direita",  318, 22, 90);

        ckAntiAlias = new CheckBox();
        ckAntiAlias.Text = "Suavização de bordas (Anti-aliasing) — melhor para círculos/diagonais";
        ckAntiAlias.Left = 15; ckAntiAlias.Top = 248; ckAntiAlias.Width = 430;
        ckAntiAlias.CheckedChanged += Mudou;
        tabMira.Controls.Add(ckAntiAlias);

        Label lblDicaMira = new Label();
        lblDicaMira.Text = "Dica: desative anti-aliasing para traços 100% nítidos pixel-a-pixel (ideal em FPS competitivo).";
        lblDicaMira.ForeColor = Color.Gray; lblDicaMira.Left = 15; lblDicaMira.Top = 278; lblDicaMira.Width = 430; lblDicaMira.Height = 30;
        tabMira.Controls.Add(lblDicaMira);

        // ===========================================================
        // ABA 2: BRAÇOS INDIVIDUAIS
        // ===========================================================
        ckBracosIndividuais = new CheckBox();
        ckBracosIndividuais.Text = "Ativar comprimentos individuais por braço";
        ckBracosIndividuais.Font = new Font(Font, FontStyle.Bold);
        ckBracosIndividuais.Left = 15; ckBracosIndividuais.Top = 15; ckBracosIndividuais.Width = 390;
        ckBracosIndividuais.CheckedChanged += delegate(object sender, EventArgs e)
        {
            bool ativo = ckBracosIndividuais.Checked;
            if (!ativo)
            {
                // Zerar os individuais para usar o global
                cfg.TamanhoCima = cfg.TamanhoBaixo = cfg.TamanhoEsquerda = cfg.TamanhoDireita = 0;
            }
            else
            {
                // Preenche com o tamanho global atual como ponto de partida
                if (!carregando)
                {
                    cfg.TamanhoCima     = cfg.Tamanho;
                    cfg.TamanhoBaixo    = cfg.Tamanho;
                    cfg.TamanhoEsquerda = cfg.Tamanho;
                    cfg.TamanhoDireita  = cfg.Tamanho;
                }
            }
            AtualizarEstado();
            if (!carregando) { picPreview.Invalidate(); dono.Aplicar(); }
        };
        tabBracos.Controls.Add(ckBracosIndividuais);

        Label lblBracosInfo = new Label();
        lblBracosInfo.Text = "Quando ativo, cada braço tem seu comprimento independente.\nValor 0 = usa o Tamanho Global da aba Mira.";
        lblBracosInfo.ForeColor = Color.DimGray; lblBracosInfo.Left = 15; lblBracosInfo.Top = 48; lblBracosInfo.Width = 420; lblBracosInfo.Height = 32;
        tabBracos.Controls.Add(lblBracosInfo);

        // Diagrama visual das setas nos sliders
        tbTamCima  = AddSlider(tabBracos, "▲ Cima",      92,  0, 100, out lbTamCima);
        tbTamBaixo = AddSlider(tabBracos, "▼ Baixo",     132, 0, 100, out lbTamBaixo);
        tbTamEsq   = AddSlider(tabBracos, "◄ Esquerda",  172, 0, 100, out lbTamEsq);
        tbTamDir   = AddSlider(tabBracos, "► Direita",   212, 0, 100, out lbTamDir);

        Button btnIgualar = new Button();
        btnIgualar.Text = "↔ Igualar todos ao Tamanho Global";
        btnIgualar.Left = 15; btnIgualar.Top = 262; btnIgualar.Width = 240; btnIgualar.Height = 28;
        btnIgualar.Click += delegate
        {
            cfg.TamanhoCima = cfg.TamanhoBaixo = cfg.TamanhoEsquerda = cfg.TamanhoDireita = cfg.Tamanho;
            Sincronizar();
            dono.Aplicar();
        };
        tabBracos.Controls.Add(btnIgualar);

        Button btnZerarBracos = new Button();
        btnZerarBracos.Text = "⟳ Resetar (usar Global)";
        btnZerarBracos.Left = 265; btnZerarBracos.Top = 262; btnZerarBracos.Width = 165; btnZerarBracos.Height = 28;
        btnZerarBracos.Click += delegate
        {
            cfg.TamanhoCima = cfg.TamanhoBaixo = cfg.TamanhoEsquerda = cfg.TamanhoDireita = 0;
            ckBracosIndividuais.Checked = false;
            Sincronizar();
            dono.Aplicar();
        };
        tabBracos.Controls.Add(btnZerarBracos);

        Label lblBracosDica = new Label();
        lblBracosDica.Text = "Exemplo: Cima=0, Baixo=8, Esq=4, Dir=4 → mira estilo sniper assimétrica.";
        lblBracosDica.ForeColor = Color.DarkGreen; lblBracosDica.Left = 15; lblBracosDica.Top = 300; lblBracosDica.Width = 430; lblBracosDica.Height = 20;
        tabBracos.Controls.Add(lblBracosDica);

        // ===========================================================
        // ABA 3: PONTO CENTRAL
        // ===========================================================
        ckPonto = new CheckBox();
        ckPonto.Text = "Exibir ponto central"; ckPonto.Font = new Font(Font, FontStyle.Bold);
        ckPonto.Left = 15; ckPonto.Top = 15; ckPonto.Width = 300;
        ckPonto.CheckedChanged += Mudou;
        tabPonto.Controls.Add(ckPonto);

        tbTamPonto = AddSlider(tabPonto, "Tamanho do ponto", 50, 1, 30, out lbTamPonto);

        AddLabel(tabPonto, "Formato:", 15, 94, 80);
        cbFormatoPonto = new ComboBox(); cbFormatoPonto.DropDownStyle = ComboBoxStyle.DropDownList;
        cbFormatoPonto.Items.AddRange(new object[] { "Quadrado (pixel exato)", "Círculo (redondo)" });
        cbFormatoPonto.Left = 100; cbFormatoPonto.Top = 90; cbFormatoPonto.Width = 210;
        cbFormatoPonto.SelectedIndexChanged += Mudou;
        tabPonto.Controls.Add(cbFormatoPonto);

        tbOpPonto = AddSlider(tabPonto, "Opacidade", 128, 10, 100, out lbOpPonto);

        ckCorPropriaPonto = new CheckBox();
        ckCorPropriaPonto.Text = "Cor própria do ponto (diferente da mira)";
        ckCorPropriaPonto.Left = 15; ckCorPropriaPonto.Top = 170; ckCorPropriaPonto.Width = 350;
        ckCorPropriaPonto.CheckedChanged += Mudou;
        tabPonto.Controls.Add(ckCorPropriaPonto);

        AddLabel(tabPonto, "Cor do ponto:", 15, 202, 100);
        prevCorPonto = new Panel(); prevCorPonto.Left = 125; prevCorPonto.Top = 198; prevCorPonto.Width = 26; prevCorPonto.Height = 26; prevCorPonto.BorderStyle = BorderStyle.FixedSingle;
        tabPonto.Controls.Add(prevCorPonto);
        btnCorPonto = new Button(); btnCorPonto.Text = "Escolher..."; btnCorPonto.Left = 158; btnCorPonto.Top = 197; btnCorPonto.Width = 100; btnCorPonto.Height = 28;
        btnCorPonto.Click += delegate {
            using (ColorDialog dlg = new ColorDialog()) { dlg.FullOpen = true; dlg.Color = cfg.CorPonto;
                if (dlg.ShowDialog(this) == DialogResult.OK) { cfg.CorPonto = dlg.Color; prevCorPonto.BackColor = cfg.CorPonto; dono.Aplicar(); }
            }
        };
        tabPonto.Controls.Add(btnCorPonto);

        ckContornoPonto = new CheckBox(); ckContornoPonto.Text = "Aplicar contorno também no ponto central";
        ckContornoPonto.Left = 15; ckContornoPonto.Top = 238; ckContornoPonto.Width = 360;
        ckContornoPonto.CheckedChanged += Mudou;
        tabPonto.Controls.Add(ckContornoPonto);

        Label lblDicaPonto = new Label();
        lblDicaPonto.Text = "Dica: Tamanho 1px = 1 único pixel perfeito no centro da tela (máxima precisão).";
        lblDicaPonto.ForeColor = Color.DarkGreen; lblDicaPonto.Left = 15; lblDicaPonto.Top = 275; lblDicaPonto.Width = 430; lblDicaPonto.Height = 20;
        tabPonto.Controls.Add(lblDicaPonto);

        // ===========================================================
        // ABA 4: CONTORNO
        // ===========================================================
        ckContorno = new CheckBox(); ckContorno.Text = "Ativar contorno externo"; ckContorno.Font = new Font(Font, FontStyle.Bold);
        ckContorno.Left = 15; ckContorno.Top = 15; ckContorno.Width = 300;
        ckContorno.CheckedChanged += Mudou;
        tabCont.Controls.Add(ckContorno);

        tbOpContorno   = AddSlider(tabCont, "Opacidade",  52,  0, 100, out lbOpContorno);
        tbEspContorno  = AddSlider(tabCont, "Espessura",  92,  1,  10, out lbEspContorno);
        tbBorraoContorno = AddSlider(tabCont, "Borrão / Glow", 132, 0, 10, out lbBorraoContorno);

        AddLabel(tabCont, "Cor:", 15, 178, 80);
        prevCorContorno = new Panel(); prevCorContorno.Left = 100; prevCorContorno.Top = 174; prevCorContorno.Width = 26; prevCorContorno.Height = 26; prevCorContorno.BorderStyle = BorderStyle.FixedSingle;
        tabCont.Controls.Add(prevCorContorno);
        btnCorContorno = new Button(); btnCorContorno.Text = "Escolher..."; btnCorContorno.Left = 134; btnCorContorno.Top = 173; btnCorContorno.Width = 110; btnCorContorno.Height = 28;
        btnCorContorno.Click += delegate {
            using (ColorDialog dlg = new ColorDialog()) { dlg.FullOpen = true; dlg.Color = cfg.CorContorno;
                if (dlg.ShowDialog(this) == DialogResult.OK) { cfg.CorContorno = dlg.Color; prevCorContorno.BackColor = cfg.CorContorno; dono.Aplicar(); }
            }
        };
        tabCont.Controls.Add(btnCorContorno);

        AddLabel(tabCont, "Cores rápidas:", 15, 220, 100);
        Color[] preContorno = new Color[] { Color.Black, Color.FromArgb(30, 30, 30), Color.White, Color.Red, Color.Yellow };
        for (int i = 0; i < preContorno.Length; i++)
        {
            Color corC = preContorno[i];
            Panel pp = new Panel(); pp.Width = 24; pp.Height = 24; pp.Left = 120 + i * 32; pp.Top = 217;
            pp.BackColor = corC; pp.BorderStyle = BorderStyle.FixedSingle; pp.Cursor = Cursors.Hand;
            pp.Click += delegate { cfg.CorContorno = corC; prevCorContorno.BackColor = corC; dono.Aplicar(); };
            tabCont.Controls.Add(pp);
        }

        Label lblBorraoInfo = new Label();
        lblBorraoInfo.Text = "O Borrão/Glow gera um halo suave ao redor da mira usando múltiplas camadas\n" +
                              "com alpha decrescente. 0 = sólido nítido, 10 = glow intenso.\n" +
                              "O contorno preto com Glow 3–5 é o mais popular em jogos FPS.";
        lblBorraoInfo.ForeColor = Color.DimGray; lblBorraoInfo.Left = 15; lblBorraoInfo.Top = 258; lblBorraoInfo.Width = 430; lblBorraoInfo.Height = 50;
        tabCont.Controls.Add(lblBorraoInfo);

        // ===========================================================
        // ABA 5: CORES & OPACIDADE
        // ===========================================================
        tbOp = AddSlider(tabCores, "Opacidade geral", 20, 10, 100, out lbOp);

        AddLabel(tabCores, "Cor principal:", 15, 68, 100);
        prevCor = new Panel(); prevCor.Left = 125; prevCor.Top = 64; prevCor.Width = 26; prevCor.Height = 26; prevCor.BorderStyle = BorderStyle.FixedSingle;
        tabCores.Controls.Add(prevCor);
        btnCor = new Button(); btnCor.Text = "Paleta completa..."; btnCor.Left = 160; btnCor.Top = 63; btnCor.Width = 160; btnCor.Height = 28;
        btnCor.Click += delegate {
            using (ColorDialog dlg = new ColorDialog()) { dlg.FullOpen = true; dlg.Color = cfg.Cor;
                if (dlg.ShowDialog(this) == DialogResult.OK) { cfg.Cor = dlg.Color; prevCor.BackColor = cfg.Cor; dono.Aplicar(); }
            }
        };
        tabCores.Controls.Add(btnCor);

        AddLabel(tabCores, "Cores rápidas:", 15, 110, 100);
        Color[] pre = new Color[] {
            Color.Lime, Color.Red, Color.Cyan, Color.Yellow, Color.White,
            Color.Magenta, Color.Orange, Color.DeepPink, Color.DeepSkyBlue, Color.Black
        };
        for (int i = 0; i < pre.Length; i++)
        {
            Color cor = pre[i];
            Panel pp = new Panel();
            pp.Width = 28; pp.Height = 28; pp.Left = 15 + (i % 5) * 40; pp.Top = 140 + (i / 5) * 38;
            pp.BackColor = cor; pp.BorderStyle = BorderStyle.FixedSingle; pp.Cursor = Cursors.Hand;
            pp.Click += delegate { cfg.Cor = cor; prevCor.BackColor = cor; dono.Aplicar(); };
            tabCores.Controls.Add(pp);
        }

        // ===========================================================
        // ABA 6: POSICAO & PRESETS
        // ===========================================================
        AddLabel(tabPos, "Offset X / Y:", 15, 18, 90);
        nudX = new NumericUpDown(); nudX.Minimum = -500; nudX.Maximum = 500; nudX.Left = 110; nudX.Top = 15; nudX.Width = 65; nudX.ValueChanged += Mudou;
        tabPos.Controls.Add(nudX);
        nudY = new NumericUpDown(); nudY.Minimum = -500; nudY.Maximum = 500; nudY.Left = 185; nudY.Top = 15; nudY.Width = 65; nudY.ValueChanged += Mudou;
        tabPos.Controls.Add(nudY);

        Button btnResetPos = new Button(); btnResetPos.Text = "🎯 Centralizar"; btnResetPos.Left = 260; btnResetPos.Top = 14; btnResetPos.Width = 120; btnResetPos.Height = 26;
        btnResetPos.Click += delegate { cfg.OffX = 0; cfg.OffY = 0; nudX.Value = 0; nudY.Value = 0; dono.Aplicar(); };
        tabPos.Controls.Add(btnResetPos);

        GroupBox gbPresets = new GroupBox();
        gbPresets.Text = "Presets (1 clique)"; gbPresets.Left = 15; gbPresets.Top = 55; gbPresets.Width = 430; gbPresets.Height = 160;
        tabPos.Controls.Add(gbPresets);

        string[] nomesPresets = new string[] {
            "Micro Ponto 1px",  "Ponto CS 3px",
            "Cruz CS2/Valorant","Cruz Aberta",
            "Mira em T",        "Círculo + Glow",
            "Círculo + Cruz",   "Caixa"
        };
        for (int i = 0; i < nomesPresets.Length; i++)
        {
            int pid = i;
            Button bp = new Button(); bp.Text = nomesPresets[i]; bp.Left = 10 + (i % 2) * 205; bp.Top = 20 + (i / 2) * 32; bp.Width = 195; bp.Height = 28;
            bp.Click += delegate { cfg.AplicarPreset(pid); dono.Aplicar(); Sincronizar(); };
            gbPresets.Controls.Add(bp);
        }

        GroupBox gbAtalhos = new GroupBox();
        gbAtalhos.Text = "Atalhos Globais"; gbAtalhos.Left = 15; gbAtalhos.Top = 225; gbAtalhos.Width = 430; gbAtalhos.Height = 100;
        tabPos.Controls.Add(gbAtalhos);
        Label lblAtlh = new Label(); lblAtlh.Left = 10; lblAtlh.Top = 18; lblAtlh.Width = 410; lblAtlh.Height = 72;
        lblAtlh.Text = "• Insert (Ins): FECHA o programa imediatamente\n• Ctrl+Alt+S: Abre / fecha este painel\n• Ctrl+Alt+H: Oculta / exibe a mira\n• Ctrl+Alt+Setas: Move a mira pixel a pixel";
        gbAtalhos.Controls.Add(lblAtlh);

        // ===========================================================
        // BOTÕES INFERIORES
        // ===========================================================
        Button btnSalvar = new Button(); btnSalvar.Text = "💾 Salvar"; btnSalvar.Left = 12; btnSalvar.Top = 597; btnSalvar.Width = 90; btnSalvar.Height = 32;
        btnSalvar.Click += delegate { cfg.Salvar(); MessageBox.Show(this, "Salvo em crosshair.ini!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information); };
        Controls.Add(btnSalvar);

        Button btnPadrao = new Button(); btnPadrao.Text = "⟳ Restaurar"; btnPadrao.Left = 108; btnPadrao.Top = 597; btnPadrao.Width = 95; btnPadrao.Height = 32;
        btnPadrao.Click += delegate { cfg.CopiarDe(new Config()); dono.Aplicar(); Sincronizar(); };
        Controls.Add(btnPadrao);

        Button btnFechar = new Button(); btnFechar.Text = "✕ Fechar (Esc)"; btnFechar.Left = 209; btnFechar.Top = 597; btnFechar.Width = 120; btnFechar.Height = 32;
        btnFechar.Click += delegate { cfg.Salvar(); Hide(); };
        Controls.Add(btnFechar);

        Button btnSair = new Button(); btnSair.Text = "⏻ Sair do App"; btnSair.Left = 335; btnSair.Top = 597; btnSair.Width = 143; btnSair.Height = 32;
        btnSair.BackColor = Color.FromArgb(210, 50, 50); btnSair.ForeColor = Color.White;
        btnSair.Font = new Font(Font, FontStyle.Bold); btnSair.FlatStyle = FlatStyle.Flat;
        btnSair.Click += delegate { Crosshair.Encerrar(); };
        Controls.Add(btnSair);

        ResumeLayout(false);
        carregando = false;
        Sincronizar();
    }

    // ----------------------------------------------------------------
    void DesenharPreview(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(Color.FromArgb(24, 24, 24));
        int cx = picPreview.Width  / 2;
        int cy = picPreview.Height / 2;
        using (Pen pGrid = new Pen(Color.FromArgb(45, 45, 45), 1))
        {
            g.DrawLine(pGrid, 0, cy, picPreview.Width, cy);
            g.DrawLine(pGrid, cx, 0, cx, picPreview.Height);
        }
        Config.DesenharMira(g, cx, cy, cfg);
    }

    Label AddLabel(Control parent, string texto, int x, int y, int w)
    {
        Label l = new Label(); l.Text = texto; l.Left = x; l.Top = y; l.Width = w;
        parent.Controls.Add(l); return l;
    }

    CheckBox AddCheck(Control parent, string texto, int x, int y, int w)
    {
        CheckBox ck = new CheckBox(); ck.Text = texto; ck.Left = x; ck.Top = y; ck.Width = w;
        ck.CheckedChanged += Mudou; parent.Controls.Add(ck); return ck;
    }

    TrackBar AddSlider(Control parent, string titulo, int y, int min, int max, out Label valor)
    {
        AddLabel(parent, titulo, 15, y + 4, 110);
        TrackBar tb = new TrackBar(); tb.AutoSize = false;
        tb.Left = 130; tb.Top = y; tb.Width = 220; tb.Height = 32;
        tb.Minimum = min; tb.Maximum = max; tb.TickStyle = TickStyle.None;
        tb.ValueChanged += Mudou; parent.Controls.Add(tb);
        valor = new Label(); valor.Left = 355; valor.Top = y + 4; valor.Width = 60;
        parent.Controls.Add(valor);
        return tb;
    }

    public void Sincronizar()
    {
        carregando = true;

        cbEstilo.SelectedIndex = cfg.Estilo;
        tbTam.Value = cfg.Tamanho;
        tbEsp.Value = cfg.Espessura;
        tbVao.Value = cfg.Vao;
        tbOp.Value  = cfg.Opacidade;

        // Bracos individuais
        bool temInd = cfg.TamanhoCima > 0 || cfg.TamanhoBaixo > 0 || cfg.TamanhoEsquerda > 0 || cfg.TamanhoDireita > 0;
        ckBracosIndividuais.Checked = temInd;
        tbTamCima.Value  = cfg.TamanhoCima;
        tbTamBaixo.Value = cfg.TamanhoBaixo;
        tbTamEsq.Value   = cfg.TamanhoEsquerda;
        tbTamDir.Value   = cfg.TamanhoDireita;

        ckContorno.Checked         = cfg.Contorno;
        tbOpContorno.Value         = cfg.OpacidadeContorno;
        tbEspContorno.Value        = cfg.EspessuraContorno;
        tbBorraoContorno.Value     = cfg.BorraoContorno;

        ckPonto.Checked            = cfg.PontoCentral;
        tbTamPonto.Value           = cfg.TamanhoPonto;
        cbFormatoPonto.SelectedIndex = cfg.FormatoPonto;
        ckCorPropriaPonto.Checked  = cfg.CorPropriaPonto;
        tbOpPonto.Value            = cfg.OpacidadePonto;
        ckContornoPonto.Checked    = cfg.ContornoPonto;

        ckCima.Checked  = cfg.LinhaCima;
        ckBaixo.Checked = cfg.LinhaBaixo;
        ckEsq.Checked   = cfg.LinhaEsquerda;
        ckDir.Checked   = cfg.LinhaDireita;

        ckAntiAlias.Checked = cfg.AntiAliasing;

        nudX.Value = cfg.OffX;
        nudY.Value = cfg.OffY;

        prevCor.BackColor         = cfg.Cor;
        prevCorContorno.BackColor = cfg.CorContorno;
        prevCorPonto.BackColor    = cfg.CorPonto;

        carregando = false;
        AtualizarEstado();
        picPreview.Invalidate();
    }

    void Mudou(object sender, EventArgs e)
    {
        if (carregando) return;

        cfg.Estilo    = cbEstilo.SelectedIndex;
        cfg.Tamanho   = tbTam.Value;
        cfg.Espessura = tbEsp.Value;
        cfg.Vao       = tbVao.Value;
        cfg.Opacidade = tbOp.Value;

        // Bracos individuais: só lê se o checkbox estiver ativo
        if (ckBracosIndividuais.Checked)
        {
            cfg.TamanhoCima      = tbTamCima.Value;
            cfg.TamanhoBaixo     = tbTamBaixo.Value;
            cfg.TamanhoEsquerda  = tbTamEsq.Value;
            cfg.TamanhoDireita   = tbTamDir.Value;
        }
        else
        {
            cfg.TamanhoCima = cfg.TamanhoBaixo = cfg.TamanhoEsquerda = cfg.TamanhoDireita = 0;
        }

        cfg.Contorno           = ckContorno.Checked;
        cfg.OpacidadeContorno  = tbOpContorno.Value;
        cfg.EspessuraContorno  = tbEspContorno.Value;
        cfg.BorraoContorno     = tbBorraoContorno.Value;

        cfg.PontoCentral       = ckPonto.Checked;
        cfg.TamanhoPonto       = tbTamPonto.Value;
        cfg.FormatoPonto       = cbFormatoPonto.SelectedIndex;
        cfg.CorPropriaPonto    = ckCorPropriaPonto.Checked;
        cfg.OpacidadePonto     = tbOpPonto.Value;
        cfg.ContornoPonto      = ckContornoPonto.Checked;

        cfg.LinhaCima      = ckCima.Checked;
        cfg.LinhaBaixo     = ckBaixo.Checked;
        cfg.LinhaEsquerda  = ckEsq.Checked;
        cfg.LinhaDireita   = ckDir.Checked;

        cfg.AntiAliasing = ckAntiAlias.Checked;
        cfg.OffX = (int)nudX.Value;
        cfg.OffY = (int)nudY.Value;

        AtualizarEstado();
        picPreview.Invalidate();
        dono.Aplicar();
    }

    void AtualizarEstado()
    {
        int s = cbEstilo.SelectedIndex;

        lbTam.Text  = tbTam.Value  + " px";
        lbEsp.Text  = tbEsp.Value  + " px";
        lbVao.Text  = tbVao.Value  + " px";
        lbOp.Text   = tbOp.Value   + " %";

        lbOpContorno.Text      = tbOpContorno.Value      + " %";
        lbEspContorno.Text     = tbEspContorno.Value     + " px";
        lbBorraoContorno.Text  = tbBorraoContorno.Value  == 0 ? "Sem borrão" : "Nível " + tbBorraoContorno.Value;

        lbTamPonto.Text = tbTamPonto.Value + " px";
        lbOpPonto.Text  = tbOpPonto.Value  + " %";

        bool temVao = (s == 0 || s == 2 || s == 5 || s == 6 || s == 7 || s == 8 || s == 9);
        tbVao.Enabled = temVao;

        bool permitePonto = (s != 3);
        ckPonto.Enabled = permitePonto;
        bool pontAtivo = ckPonto.Checked || s == 3;
        tbTamPonto.Enabled = pontAtivo; cbFormatoPonto.Enabled = pontAtivo;
        ckCorPropriaPonto.Enabled = pontAtivo; btnCorPonto.Enabled = pontAtivo && ckCorPropriaPonto.Checked;
        tbOpPonto.Enabled = pontAtivo; ckContornoPonto.Enabled = pontAtivo;

        tbOpContorno.Enabled      = ckContorno.Checked;
        tbEspContorno.Enabled     = ckContorno.Checked;
        tbBorraoContorno.Enabled  = ckContorno.Checked;
        btnCorContorno.Enabled    = ckContorno.Checked;

        // Bracos individuais
        bool bracosAtivos = ckBracosIndividuais.Checked;
        tbTamCima.Enabled  = bracosAtivos;
        tbTamBaixo.Enabled = bracosAtivos;
        tbTamEsq.Enabled   = bracosAtivos;
        tbTamDir.Enabled   = bracosAtivos;

        lbTamCima.Text  = tbTamCima.Value  == 0 ? "(Global)" : tbTamCima.Value  + " px";
        lbTamBaixo.Text = tbTamBaixo.Value == 0 ? "(Global)" : tbTamBaixo.Value + " px";
        lbTamEsq.Text   = tbTamEsq.Value   == 0 ? "(Global)" : tbTamEsq.Value   + " px";
        lbTamDir.Text   = tbTamDir.Value   == 0 ? "(Global)" : tbTamDir.Value   + " px";
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Insert) { Crosshair.Encerrar(); return; }
        if (e.KeyCode == Keys.Escape) { cfg.Salvar(); Hide(); return; }
        base.OnKeyDown(e);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        cfg.Salvar();
        if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); }
        base.OnFormClosing(e);
    }
}
