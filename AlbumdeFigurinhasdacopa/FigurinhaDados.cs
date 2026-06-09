using System.Collections.Generic;

namespace AlbumdeFigurinhasdacopa
{
    public class FigurinhaDados
    {
        public string Nome { get; set; }
        public string Selecao { get; set; }
        public string Imagem { get; set; }
        public bool Favorita { get; set; }

        public static List<FigurinhaDados> Album =
            new List<FigurinhaDados>();
    }
}