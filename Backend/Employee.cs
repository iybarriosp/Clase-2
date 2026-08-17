using System.Dynamic;

namespace Backend;
//clase abstracta
public abstract class Employee
{
    //Constructors (2)
    protected Employee(int id, String firstName, String lastname, Date bornDate, Date hireDate, bool isActive)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastname;
        BornDate = bornDate;
        HireDate = hireDate;
        IsActive = isActive;

    }

    //Properties (1)
    public int Id {get; set;} //No se quiere tener empleados sin identificación

    public String FirstName {get; set;} = null!; //No se quiere tener empleados sin nombre

    public String LastName {get; set;} = null!; //No se quiere tener empleados sin apellido

    public Date BornDate {get; set;} = null!;//uso la clase Date ya que ahi ya se hizo lo de las fechas y no volver hacer lo

    public Date HireDate {get; set;} = null!; //Con null se especifica que no se quiere tener empleados sin estas fechas

    public bool IsActive {get; set;}   

    //Methods publics (3)

    public abstract decimal GetValueToPay(); //significa que etse metodo no se va a definir en esta clase, eso se calculará en otra clase

    public override string ToString() //Metodo que se usa para mostrar los datos en el formato establecido con To String
    {
        return $"{Id}\t{FirstName} {LastName}\n\t" +
        $"Born date:..... {BornDate,20}\n\t" +
        $"Hire date:..... {HireDate,20}\n\t" +
        $"Salary:........{GetValueToPay(),20:C2}";
    }
        
    //Methods privates
}