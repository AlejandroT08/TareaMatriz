using System;

namespace TareaLogica
{
    class MatrizCuadrada
    {
        private int _orden;

        public int[,] Matriz { get; set; }

        public int Orden
        {
            get { return _orden; }
            set
            {
                _orden = value;
                Matriz = new int[_orden, _orden];
                LlenarMatriz();
            }
        }

        public MatrizCuadrada(int orden)
        {
            _orden = orden;
            Matriz = new int[orden, orden];
            LlenarMatriz();
        }

        private void LlenarMatriz()
        {
            for (int i = 0; i < _orden; i++)
                for (int j = 0; j < _orden; j++)
                    Matriz[i, j] = (i + 1) - j;
        }

        public void MostrarMatriz()
        {
            for (int i = 0; i < _orden; i++)
            {
                for (int j = 0; j < _orden; j++)
                    Console.Write("{0,5}", Matriz[i, j]);
                Console.WriteLine();
            }
        }

        public int Sumatoria
        {
            get
            {
                int suma = 0;
                for (int i = 0; i < _orden; i++)
                    for (int j = 0; j < _orden; j++)
                        suma += Matriz[i, j];
                return suma;
            }
        }

        public int ValorMaximo
        {
            get
            {
                int max = Matriz[0, 0];
                for (int i = 0; i < _orden; i++)
                    for (int j = 0; j < _orden; j++)
                        if (Matriz[i, j] > max)
                            max = Matriz[i, j];
                return max;
            }
        }
        public int ValorMinimo
        {
            get
            {
                int min = Matriz[0, 0];
                for (int i = 0; i < _orden; i++)
                    for (int j = 0; j < _orden; j++)
                        if (Matriz[i, j] < min)
                            min = Matriz[i, j];
                return min;
            }
        }
    }
}