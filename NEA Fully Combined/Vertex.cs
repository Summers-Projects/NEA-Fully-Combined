using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA_Fully_Combined
{
    internal class Vertex
    {
        private List<int> Options = new List<int>();
        private Card card;
        private int Parent;
        private bool visited;
        public void SetVertexCard(Card deckCard)
        {
            card = deckCard;
        }
        public void SetvertexParent(int parent)
        {
            Parent = parent;
        }
        public void SetVertexOptions(List<int> options)
        {
            Options = options;
        }
        public void SetVisited(bool IsVisited)
        {
            visited = IsVisited;
        }
        public Card GetCard()
        {
            return card;
        }
        public List<int> GetOptions()
        {
            return Options;
        }
        public int GetParent()
        {
            return Parent;
        }
        public bool GetVisited()
        {
            return visited;
        }
    }
}
