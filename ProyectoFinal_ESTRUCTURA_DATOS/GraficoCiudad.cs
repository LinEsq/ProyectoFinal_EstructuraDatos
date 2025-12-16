using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal_ESTRUCTURA_DATOS
{
    public class GraficoCiudad
    {
        public const int INF = 999999;

        public List<string> Nombres { get; }
        public int N => Nombres.Count;

        public Dictionary<string, int> NombreAIndice { get; }
        public Dictionary<int, string> IndiceANombre { get; }

        public int[,] Matriz { get; }

        public GraficoCiudad(List<string> nombres)
        {
            Nombres = nombres;
            NombreAIndice = new Dictionary<string, int>();
            IndiceANombre = new Dictionary<int, string>();

            for (int i = 0; i < nombres.Count; i++)
            {
                NombreAIndice[nombres[i]] = i;
                IndiceANombre[i] = nombres[i];
            }

            Matriz = new int[N, N];
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                    Matriz[i, j] = (i == j) ? 0 : INF;
        }

        public void AgregarArista(string a, string b, int peso)
        {
            int i = NombreAIndice[a];
            int j = NombreAIndice[b];
            Matriz[i, j] = peso;
            Matriz[j, i] = peso;
        }

        //DIJKSTRA
        public (int[] dist, int[] prev) Dijkstra(int origen)
        {
            int[] dist = Enumerable.Repeat(INF, N).ToArray();
            int[] prev = Enumerable.Repeat(-1, N).ToArray();
            bool[] visitado = new bool[N];

            dist[origen] = 0;

            for (int k = 0; k < N; k++)
            {
                int u = -1, min = INF;

                for (int i = 0; i < N; i++)
                    if (!visitado[i] && dist[i] < min)
                    {
                        min = dist[i];
                        u = i;
                    }

                if (u == -1) break;
                visitado[u] = true;

                for (int v = 0; v < N; v++)
                {
                    if (Matriz[u, v] < INF && dist[u] + Matriz[u, v] < dist[v])
                    {
                        dist[v] = dist[u] + Matriz[u, v];
                        prev[v] = u;
                    }
                }
            }

            return (dist, prev);
        }

        public List<int> ReconstruirRuta(int origen, int destino, int[] prev)
        {
            List<int> ruta = new List<int>();
            int actual = destino;

            while (actual != -1)
            {
                ruta.Add(actual);
                if (actual == origen) break;
                actual = prev[actual];
            }

            ruta.Reverse();
            return ruta;
        }

        //WARSHALL
        public bool[,] Warshall()
        {
            bool[,] reach = new bool[N, N];

            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                    reach[i, j] = Matriz[i, j] < INF;

            for (int k = 0; k < N; k++)
                for (int i = 0; i < N; i++)
                    for (int j = 0; j < N; j++)
                        reach[i, j] |= (reach[i, k] && reach[k, j]);

            return reach;
        }

        //FLOYD
        public int[,] Floyd()
        {
            int[,] dist = (int[,])Matriz.Clone();

            for (int k = 0; k < N; k++)
                for (int i = 0; i < N; i++)
                    for (int j = 0; j < N; j++)
                        if (dist[i, k] + dist[k, j] < dist[i, j])
                            dist[i, j] = dist[i, k] + dist[k, j];

            return dist;
        }
        public (int[,] dist, int[,] next) FloydConRuta()
        {
            int[,] dist = (int[,])Matriz.Clone();
            int[,] next = new int[N, N];

            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    if (i == j || dist[i, j] >= INF) next[i, j] = -1;
                    else next[i, j] = j;
                }
            }

            //Floyd
            for (int k = 0; k < N; k++)
                for (int i = 0; i < N; i++)
                    for (int j = 0; j < N; j++)
                    {
                        if (dist[i, k] >= INF || dist[k, j] >= INF) continue;

                        int alt = dist[i, k] + dist[k, j];
                        if (alt < dist[i, j])
                        {
                            dist[i, j] = alt;
                            next[i, j] = next[i, k];
                        }
                    }

            return (dist, next);
        }

        public List<int> RutaFloyd(int origen, int destino, int[,] next)
        {
            if (next[origen, destino] == -1) return new List<int>();

            List<int> ruta = new List<int>();
            int actual = origen;
            ruta.Add(actual);

            while (actual != destino)
            {
                actual = next[actual, destino];
                if (actual == -1) return new List<int>();
                ruta.Add(actual);
            }

            return ruta;
        }
    }
}