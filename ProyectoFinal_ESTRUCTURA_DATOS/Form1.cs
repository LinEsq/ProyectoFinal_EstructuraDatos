using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoFinal_ESTRUCTURA_DATOS
{
    public partial class Form1 : Form
    {
        private GraficoCiudad ciudad;

        public Form1()
        {
            InitializeComponent();

            List<string> lugares = new List<string>()
            {
                "Parque Norte",
                "Familia Rodriguez",
                "UCR",
                "Familia Herrera",
                "Familia Perez",
                "Universidad",
                "Clinica Roja",
                "Parque Central",
                "Clinica Gris",
                "Iglesia",
                "Centro Comercial Norte",
                "Centro Comercial Sur",
                "Familia Lopez A",
                "Familia Lopez B",
                "Parque Sur"
            };


            ciudad = new GraficoCiudad(lugares);


            ciudad.AgregarArista("Parque Norte", "Familia Perez", 3);
            ciudad.AgregarArista("Parque Norte", "Familia Rodriguez", 4);

            ciudad.AgregarArista("Familia Rodriguez", "UCR", 5);

            ciudad.AgregarArista("Familia Perez", "Universidad", 3);
            ciudad.AgregarArista("Universidad", "Parque Central", 1);
            ciudad.AgregarArista("Universidad", "Familia Lopez A", 5);
            ciudad.AgregarArista("Universidad", "Clinica Roja", 5);

            ciudad.AgregarArista("Clinica Roja", "Parque Central", 1);
            ciudad.AgregarArista("Clinica Roja", "Clinica Gris", 1);

            ciudad.AgregarArista("Clinica Gris", "Centro Comercial Norte", 1);
            ciudad.AgregarArista("Clinica Gris", "Iglesia", 2);

            ciudad.AgregarArista("Centro Comercial Norte", "Familia Herrera", 4);
            ciudad.AgregarArista("Centro Comercial Norte", "Iglesia", 1);
            ciudad.AgregarArista("Centro Comercial Norte", "Centro Comercial Sur", 3);

            ciudad.AgregarArista("Iglesia", "Parque Central", 4);
            ciudad.AgregarArista("Iglesia", "Parque Sur", 1);
            ciudad.AgregarArista("Iglesia", "Centro Comercial Sur", 3);

            ciudad.AgregarArista("Familia Lopez A", "Familia Perez", 2);
            ciudad.AgregarArista("Familia Lopez A", "Familia Lopez B", 1);
            ciudad.AgregarArista("Familia Lopez B", "Parque Sur", 1);

            ciudad.AgregarArista("Parque Sur", "Centro Comercial Sur", 2);


            cboOrigen.Items.AddRange(lugares.ToArray());
            cboDestino.Items.AddRange(lugares.ToArray());
            cboOrigen.SelectedIndex = 0;
            cboDestino.SelectedIndex = 1;
        }


        private void btnDijkstra_Click(object sender, EventArgs e)
        {
            txtSalida.Clear();

            int origen = ciudad.NombreAIndice[cboOrigen.Text];
            int destino = ciudad.NombreAIndice[cboDestino.Text];

            var (dist, prev) = ciudad.Dijkstra(origen);

            if (dist[destino] >= GraficoCiudad.INF)
            {
                txtSalida.Text = "❌ No existe ruta entre esos puntos.";
                return;
            }

            var ruta = ciudad.ReconstruirRuta(origen, destino, prev);

            txtSalida.AppendText($"Origen: {cboOrigen.Text}\r\n");
            txtSalida.AppendText($"Destino: {cboDestino.Text}\r\n");
            txtSalida.AppendText($"Distancia total: {dist[destino]}\r\n\r\n");
            txtSalida.AppendText("Ruta:\r\n");
            txtSalida.AppendText(string.Join(" -> ", ruta.Select(i => ciudad.IndiceANombre[i])));
        }

        //WARSHALL
        private void btnWarshall_Click(object sender, EventArgs e)
        {
            txtSalida.Clear();

            int origen = ciudad.NombreAIndice[cboOrigen.Text];
            int destino = ciudad.NombreAIndice[cboDestino.Text];

            bool[,] reach = ciudad.Warshall();

            txtSalida.Text = reach[origen, destino]
                ? "✅ SI existe camino entre el origen y el destino."
                : "❌ NO existe camino entre el origen y el destino.";
        }

        //FLOYD
        private void btnFloyd_Click(object sender, EventArgs e)
        {
            txtSalida.Clear();

            int origen = ciudad.NombreAIndice[cboOrigen.Text];
            int destino = ciudad.NombreAIndice[cboDestino.Text];

            int[,] dist = ciudad.Floyd();

            txtSalida.Text = dist[origen, destino] >= GraficoCiudad.INF
                ? "No existe ruta segun Floyd."
                : $"Distancia minima (Floyd): {dist[origen, destino]}";
        }
    }
}