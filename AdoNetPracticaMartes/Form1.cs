using AdoNetPracticaMartes.Models;
using AdoNetPracticaMartes.Repositories;

namespace AdoNetPracticaMartes
{
    public partial class Form1 : Form
    {
        RepositoryHospitalesEmpleados repo;
        public Form1()
        {
            InitializeComponent();
            this.repo = new RepositoryHospitalesEmpleados();
            this.LoadHospitales();
        }

        private async Task LoadHospitales()
        {
            List<string> hospitales = await this.repo.GetHospitales();
            foreach (string hosp in hospitales)
            {
                this.cmbHospitales.Items.Add(hosp);
            }
        }

        private async void cmbHospitales_SelectedIndexChanged(object sender, EventArgs e)
        {
            string nombreHospital = this.cmbHospitales.SelectedItem.ToString();
            DatosEmpleado datos = await this.repo.GetDoctoresPlantillaAsync(nombreHospital);
            List<Empleado> empleados = datos.EmpleadosHospital;
            this.lstEmpleados.Items.Clear();
            foreach (Empleado emp in empleados)
            {
                this.lstEmpleados.Items.Add(emp.apellido + " - " + emp.especialidad + " - " + emp.salario);
            }
            this.txtSumaSalarial.Text = datos.SumaSalarial.ToString();
            this.txtMediaSalarial.Text = datos.MediaSalarial.ToString();
            this.txtPersonas.Text = datos.Personas.ToString();
        }
    }
}
