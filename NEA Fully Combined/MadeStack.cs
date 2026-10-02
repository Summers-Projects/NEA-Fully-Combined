using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA_Fully_Combined
{
    internal class MadeStack
    {
        private List<Vertex> elements;
        private int rear;
        public void SetStack()
        {
            elements = new List<Vertex>();
            rear = 0;
        }
        public Vertex Pop()
        {
            Vertex PopCard = elements[rear - 1];
            elements.RemoveAt(rear - 1);
            rear--;
            return PopCard;
        }
        public void Push(Vertex vertices)
        {
            elements.Add(vertices);
            rear++;
        }
        public Vertex Peek()
        {
            Vertex PeekCard = elements[rear - 1];
            return PeekCard;
        }
        public bool Contains(Vertex vertices)
        {
            if (elements.Contains(vertices) == true)
            {
                return true;
            }
            return false;
        }
        public int Count()
        {
            return elements.Count;
        }
    }
}
