//Conectar Backend a Frontend
using Backend;

try
{
    //CLASE DATE
    //var date1 = new Date(); // usar constructor de la fecha por defecto (3)
    //var date2 = new Date(2027, 2, 29);//Fecha enviada con parametros
    //var date3 = new Date(1991, 5, 25);
    //Console.WriteLine(date1.ToString());
    //Console.WriteLine(date2.ToString());
    //Console.WriteLine(date3.ToString());

    //CLASE SALARYEMPLOYEE
    //var employee1 = new SalaryEmployee(1110,"Ivett","Barrios", new Date(1993,11,17), new Date(2025,07,16), true, 3200000);
    //Console.WriteLine(employee1);

    //CLASE COMMISSIONEMPLOYEE
    var employee1 = new SalaryEmployee(1110,"Ivett","Barrios", new Date(1993,11,17), new Date(2025,07,16), true, 3200000);
    var employee2 = new CommissionEmployee(1152,"Estefania","Perez", new Date(1991,5,25), new Date(2024,07,18), true, 0.03f, 800000000);
    var employee3= new CommissionEmployee(1124,"Vildar","Barrios", new Date(1997,12,24), new Date(2026,05,21), true, 0.03f, 260000000);
    
    var employees = new List<Employee> {employee1, employee2, employee3}; //imprimir tanto empleados asalariados como no asalariados
    foreach (var employee in employees)
    {
        Console.WriteLine(employee);
        Console.WriteLine("------------------------------------------------------");
    }


}
catch (Exception ex)
{
    
    Console.WriteLine(ex.Message);
}




