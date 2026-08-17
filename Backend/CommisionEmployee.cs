using Backend;

public class CommissionEmployee : Employee
{
    //CAMPOS
    private float _commissionPercentage;//command+. para encapsular el campo _commision
    private decimal _sales;

    //CONSTRUCTORS(2)
    //Se debe implementar el constructor de la clase Employee, sobre el nombre CommisionEmployee command+.

    public CommissionEmployee(int id, string firstName, string lastname, Date bornDate, Date hireDate, bool isActive, float commissionPercentage, decimal sales)
    : base(id, firstName, lastname, bornDate, hireDate, isActive)
    {
        CommissionPercentage = commissionPercentage;
        Sales = sales;
    }

    //PROPIEDADES
    public float CommissionPercentage
    { get => _commissionPercentage; 
      set => _commissionPercentage = ValidateCommissionPercentage(value); 
    }
    public decimal Sales 
    { get => _sales; 
      set => _sales = ValidateSales(value); 
    }



    //METODOS PUBLICOS
    public override decimal GetValueToPay() => _sales * (decimal)_commissionPercentage;
    

    //METODOS PRIVADOS
    private float ValidateCommissionPercentage(float commissionPercentage)
    {
        if (commissionPercentage < 0 || commissionPercentage > 0.3)
        {
          throw new Exception ($"The commission percentage: {commissionPercentage:P2}, is not valid. " ); 
        }
        return commissionPercentage;
        
    }

    private decimal ValidateSales(decimal sales)
    {
        if (sales < 0)
        {
          throw new Exception ($"The sale: {sales:P2}, are not valid. " ); 
        }
        return sales;
        
    }
}