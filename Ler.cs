using System.Collections.Generic;
using System.IO;

public static class Ler
{
    public static Dictionary<string, int> ContarPalavras(string arquivo)
    {

        string conteudo = File.ReadAllText(arquivo).ToLower() + " ";

        //meu dicionário
        Dictionary<string, int> dict = [];

        //Retirado do repositório referenciado na ordem do trabalho
        string[] stopWords = { 

    // Artigos e contrações
    "a", "o", "as", "os", "um", "uma", "uns", "umas", "ao", "à", "aos", "às",
    "do", "da", "dos", "das", "no", "na", "nos", "nas", "pelo", "pela", "pelos", "pelas",
    
    // Pronomes
    "eu", "tu", "ele", "ela", "nós", "vós", "eles", "elas", "me", "mim", "comigo",
    "te", "ti", "contigo", "se", "si", "consigo", "lhe", "nos", "vos", "lhes",
    "meu", "minha", "meus", "minhas", "teu", "tua", "teus", "tuas", "seu", "sua",
    "seus", "suas", "nosso", "nossa", "nossos", "nossas", "vosso", "vossa", "vossos", "vossas",
    
    // Preposições
    "de", "em", "por", "para", "com", "sem", "sob", "sobre", "entre", "até",
    "desde", "contra", "perante", "através", "além", "dentro", "fora", "perto",
    "longe", "durante",
    
    // Conjunções
    "e", "mas", "ou", "porque", "pois", "que", "como", "quando", "embora",
    "porém", "todavia", "contudo", "então", "também", "apesar", "caso",
    "portanto", "logo",
    
    // Verbos auxiliares e comuns
    "ser", "estar", "ter", "haver", "ir", "vir", "fazer", "poder", "dever",
    "querer", "saber", "está", "estão", "tem", "tenho", "é",
    
    // Demonstrativos
    "esse", "essa", "isso", "este", "esta", "isto", "aquele", "aquela", "aquilo",
    "aqueles", "aquelas", "deste", "desta", "destes", "destas", "disso", "daquilo",
    "nisto", "naquilo",
    
    // Localizadores
    "lá", "aqui", "ali", "onde", "aonde",
    
    // Interjeições e expressões comuns
    "ah", "oh", "ei", "oi", "olá", "opa", "eita", "nossa", "caramba", "poxa",
    "uau", "xi", "ih", "ué", "hein", "quê",
    
    // Gírias e expressões coloquiais
    "cara", "mano", "mina", "véi", "velho", "brother", "meu", "parça", "parceiro",
    "camarada", "bro", "fera", "chefe", "paizão", "mainha", "veinho", "velhinho",
    "moleque", "garoto", "menino", "menina", "guri", "guria", "piá", "piázinho",
    "gajo", "gaja", "bacana", "maneiro", "massa", "show", "top", "legal", "beleza",
    "joia", "firmeza", "daora", "dahora", "responsa", "sinistro", "brabo",
    "brabíssimo", "irado", "supimpa", "bala", "zica", "animal", "monstro", "mito", "lenda",
    
    // Abreviações e siglas comuns na internet
    "pq", "tb", "tbm", "vc", "cê", "ce", "c", "mt", "mto", "mta", "td", "tdo",
    "tda", "hj", "amg", "amigo", "amiga", "bjs", "bjss", "bjo", "bjao", "vlw",
    "flw", "fvr", "abs", "vdd", "aff", "pfv", "pfvr", "sla", "slc",
    "sdds", "tmj", "fds", "findi", "blz", "bele", "falou", "falows",
    "fmz", "fmza", "mds", "oxe", "oxi", "vey", "véi", "vix", "vish", "vcs", "tá",
    "tô", "tamos", "tamo", "cadê", "d", "pro", "pra", "q", "qualé", "tipo", "né",
    "qnd", "aki", "vamo", "vambora", "partiu", "bora", "falô", "blza", "sup", "obg",
    "pls", "ñ", "num", "msm", "sdd", "pqn", "pqns", "agr", "po", "uai",
    "trem", "bixim", "causo", "sô", "ôxe",
    
    // Regionalismos
    "bão", "ocê", "oxente", "painho", "égua", "bah", "tchê", "aham", "ahã",
    "home", "homi", "muié", "muler", "visse", "tu", "nera",
    
    // Marcadores de discurso
    "aí", "sabe", "entende", "sacou", "ok", "okay", "tranquilo", "suave",
    "fechou", "combinado", "entendido",
    
    // Expressões de afirmação e negação
    "s", "n", "yep", "nop", "ahan", "nops", "claro", "óbvio", "lógico",
    "evidente",
    
    // Expressões de quantidade e intensidade
    "bastante", "pácas", "biga",
    
    // Expressões de concordância
    "topo", "vamos",
    
    // Expressões de despedida
    "tchau", "fui", "inté", "bye", "xau", "beijo", "abraço", "abç",
    
    // Expressões de saudação
    "fala", "salve", "quali", "eae", "coé", "alô",
    
    // Expressões de agradecimento
    "valeu", "obrigado", "obrigada", "brigado", "brigadão", "grato", "gratidão",
    "thanks", "thx", "tanks", "tenks",
    
    // Termos de internet e redes sociais
    "rs", "kkkk", "haha", "hehe", "lol", "risos", "kkk", "hahaha", "postar",
    "post", "stories", "story", "feed", "timeline", "curtir", "like", "reagir",
    "compartilhar", "share", "seguir", "follow", "unfollow", "bio", "trending",
    "viral", "viralizar",
    
    // Expressões de dúvida
    "será",
    
    // Conectores expandidos
    "conforme", "aliás", "inclusive", "ademais", "afinal",
    
    // Expressões expandidas
    "você", "vocês", "porquê", "entaum", "bls", "dexa", "ocês", "nois", "nu",
    "rlx", "susto", "tru", "brodi", "não", "mais", "já", "ainda"
};
        // para tratar as pontuações
        char[] pontuacoes = { ' ', '\n', '\r', '\t', '.', ',', '!', '?', ';', ':', '(', ')', '"', '-', '_', '—' };

        string palavraAtual = "";

        for (var i = 0; i < conteudo.Length; i++)
        {
            char c = conteudo[i];
            bool ehSeparador = false;


            for (int j = 0; j < pontuacoes.Length; j++)
            {
                if (c == pontuacoes[j])
                {
                    ehSeparador = true;
                    break;
                }
            }

            if (ehSeparador)
            {
                if (palavraAtual != "")
                {
                    bool ehStopWord = false;


                    for (int k = 0; k < stopWords.Length; k++)
                    {
                        if (stopWords[k] == palavraAtual)
                        {
                            ehStopWord = true;
                            break;
                        }
                    }


                    if (!ehStopWord)
                    {
                        bool existeNoDicionario = false;


                        foreach (string chave in dict.Keys)
                        {
                            if (chave == palavraAtual)
                            {
                                existeNoDicionario = true;
                                break;
                            }
                        }

                        if (existeNoDicionario)
                        {
                            dict[palavraAtual] = dict[palavraAtual] + 1;
                        }
                        else
                        {
                            dict[palavraAtual] = 1;
                        }
                    }

                    palavraAtual = "";
                }
            }
            else
            {
                palavraAtual += c;
            }
        }

        return dict;
    }

    public static void ExibirTop10(Dictionary<string, int> palavras)
    {
        string[] top10Palavras = new string[10];
        int[] top10Frequencias = new int[10];

        for (int i = 0; i < 10; i++)
        {
            top10Frequencias[i] = 0;
        }

        foreach (var entrada in palavras)
        {
            string palavra = entrada.Key;
            int frequencia = entrada.Value;

            for (int i = 0; i < 10; i++)
            {
                if (frequencia > top10Frequencias[i])
                {
                    for (int j = 9; j > i; j--)
                    {
                        top10Palavras[j] = top10Palavras[j - 1];
                        top10Frequencias[j] = top10Frequencias[j - 1];
                    }


                    top10Palavras[i] = palavra;
                    top10Frequencias[i] = frequencia;
                    break;
                }
            }
        }

        Console.WriteLine("\nRANKING DAS 10 PALAVRAS MAIS COMUNS\n");

        for (int i = 0; i < 10; i++)
        {
            if (top10Palavras[i] != null)
            {
                Console.WriteLine($"{i + 1} - {top10Palavras[i]}: {top10Frequencias[i]} vezes");
            }
        }

        Console.WriteLine("\n");
    }
}