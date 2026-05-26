using System.Runtime.CompilerServices;

namespace EspacioPersonal {
    using EspacioCargos;
    
    public class Empleado {
        string nombre;
        public string GetNombre(){
            return nombre;
        }
        public void SetNombre(string valor){
            nombre = valor;
        }
        string apellido;
        public string GetApellido(){
            return apellido;
        }
        public void SetApellido(string valor){
            apellido = valor;
        }
        DateTime fechaNacimiento;

        public DateTime GetFechaNacimiento(){
            return fechaNacimiento;
        }
        public void SetFechaNacimiento(DateTime valor){
            fechaNacimiento = valor;
        }
        char estadoCivil;

        public char GetEstadoCivil(){
            return estadoCivil;
        }
        public void SetEstadoCivil(char valor){
            estadoCivil = valor;
        }
        DateTime fechaIngreso;
        public DateTime GetFechaIngreso(){
            return fechaIngreso;
        }
        public void SetFechaIngreso(DateTime valor){
            fechaIngreso = valor;
        }
        double sueldoBasico;
        public double GetSueldoBasico(){
            return sueldoBasico;
        }
        public void SetSueldoBasico(double valor){
            sueldoBasico = valor;
        }
        string cargo;
        public string GetCargo(){
            return cargo.ToString();
        }
        public string SetCargo(int indice){
        switch (indice){
            case 0:
                cargo = Cargos.Auxiliar.ToString();
            break;
            case 1:
                cargo = Cargos.Administrativo.ToString();
            break;
            case 2:
                cargo = Cargos.Ingeniero.ToString();
            break;
            case 3:
                cargo = Cargos.Especialista.ToString();
            break;
            case 4:
                cargo = Cargos.Investigador.ToString();
            break;
            default:
                cargo = "Sin Cargo";
            break;
        }
    }


    }
}