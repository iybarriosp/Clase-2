using Backend;

public class SalaryEmployee : Employee //indica que heredó de ls clase Employee
{
    //CAMPOS(3)
    private decimal _salary; //command+. para encapsular el campo _salary


    //CONSTRUCTORS(2)
    //Se debe implementar el constructor de la clase Employee, sobre el nombre SalaryEmployee command+.
    public SalaryEmployee(int id, string firstName, string lastname, Date bornDate, Date hireDate, bool isActive, decimal salary)
    : base(id, firstName, lastname, bornDate, hireDate, isActive)//base significa que los parametros que se envien desde la clase SalaryEmployee se reflejaran en la clase Employee
    {
        Salary = salary;
    }

    //PROPIEDADES(4)
    //Para hacer que pa propiedad Salary haga parte del constructor, command+. agregar como propiedad y se vera un nuevo paraemtro decimal salary
    public decimal Salary 
    { get => _salary; 
    set => _salary = ValidateSalary (value); 
    }//encapsulamiento creado desde _salary


    //METODOS PUBLICOS(1)
    //se debe implementar la clase abstracta de la clase Employee, sobre el nombre SalaryEmployee command+.
    public override decimal GetValueToPay() => _salary;
    
    //METODOS PRIVADOS(5)
    private decimal ValidateSalary (decimal salary)
    {
        if (salary < 2000000)
        {
          throw new Exception ($"The salary: {salary:C2}, is less than the minimum. " ); 
        }
        return salary;
        
    }

}