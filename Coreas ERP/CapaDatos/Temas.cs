using System;
using System.Drawing;
using System.Windows.Forms;

namespace Coreas_ERP.CapaPresentacion
{
    public static class Temas
    {
        // Solo dos opciones como pediste
        public enum Modo { Dark, Light }

        public static void Aplicar(Form formulario, Modo tema)
        {
            Color fondo, acento, texto;

            if (tema == Modo.Dark)
            {
                fondo = Color.FromArgb(30, 30, 30);
                acento = Color.FromArgb(63, 63, 70);
                texto = Color.White;
            }
            else // Modo Light enfocado en tu paleta
            {
                fondo = Color.FromArgb(245, 245, 245);
                acento = Color.FromArgb(0, 120, 212); // Azul profesional
                texto = Color.FromArgb(30, 30, 30);
            }

            formulario.BackColor = fondo;
            ConfigurarControles(formulario, fondo, acento, texto);
        }

        private static void ConfigurarControles(Control contenedor, Color fondo, Color acento, Color texto)
        {
            foreach (Control c in contenedor.Controls)
            {
                c.ForeColor = texto;

                if (c is Button btn)
                {
                    btn.BackColor = acento;
                    btn.ForeColor = Color.White; // Siempre blanco para resaltar en el botón
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                }

                if (c is DataGridView dgv)
                {
                    dgv.BackgroundColor = fondo;
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = acento;
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.DefaultCellStyle.BackColor = fondo;
                    dgv.DefaultCellStyle.ForeColor = texto;
                }

                // Si hay paneles o grupos, entramos a ellos
                if (c.HasChildren) ConfigurarControles(c, fondo, acento, texto);
            }
        }
    }
}