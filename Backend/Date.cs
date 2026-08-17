namespace Backend; //Donde va toda la lógica

public class Date // Esta se ha dejado publica (1)
{
    //Campos 
    private int _year; 
    private int _month;
    private int _day;

    //Constructores siempre deben ser publicos, nunca privados (2)
    public Date() //No se envian parametros si se quiere tener una fecha por defecto
    {
        Year = 1900; 
        Month = 01;
        Day = 01;
    }
    public Date(int year, int month, int day) //los datos que se le ingrese por medio de los parametros al constructor
    {
        Year = year;
        Month = month;
        Day = day;
    }

    //Propiedades- conectar las propiedades con los campos (5)
    //Serán con espejo los constructores y las propiedades por eso sus nombres se pueden dejar con mayuscula al inicio
    public int Year 
    { get => _year; 
      set => _year = ValidateYear (value);//validar año que no sea negativo
    }
    public int Month 
    {
      get => _month; 
      set => _month = ValidateMonth (value); 
    }
    public int Day 
    { 
      get => _day; 
      set => _day = ValidateDay (value);
    }

    //Metodos publicos
    public override string ToString()
    {
        return $"{ Year:0000}/{ Month:00}/{ Day:00}"; 
        //Para ver literal las fechas anteriormente dateadas (4) Da igual usar el metodo o la propiedad ya que ambas se llaman iguales
        //las buenas practicas dicen que se use la propiedad y no el atributo
    }

    //Metodods privados
    //se crea un metodo para validar que no se pueden ingresar ciertas
    private int ValidateYear(int year)
    {
        if (year < 0)//para años negativos
        {
            throw new Exception ($"The year: {Year} is not valid."); //Nunca usar console en backend, nunca imprimir mensaje desde el backend
        }
        return year;
    }

    //Metodo para validar mes 
    private int ValidateMonth(int month)
    {
        if ( month < 1 || month > 12 )//para que no se salga del rango de los 12 meses 
        {
            throw new Exception ($"The month: {Month} is not valid."); //Nunca usar console en backend, nunca imprimir mensaje desde el backend
        }
        return month;
    }

    //metodo validar dia, depende el mes, si el año es viciesto
     private int ValidateDay(int day) //Febrero en biciesto
    {
        if ( Month == 2 && day == 29 && IsLeapYear (Year))
        {
           return day; 
        }
        //El resto de dias de los demas meses
        if ((day >= 1 && day <= 28 && Month == 2) ||
             (day >= 1 && day <= 30 && (Month == 4 || Month == 6 || Month == 9 || Month == 11)) ||
             (day >= 1 && day <= 31 && (Month == 1 || Month == 3 || Month == 5 || Month == 7 || Month == 8 || Month == 10 || Month == 12)))
        {
            return day;
        }
        throw new Exception ($"The day: {day} is not valid in the year: {Year} in the month {Month} ");
        
    }

    //Metodo año biciesto

    private bool IsLeapYear(int year)
    {
        return year % 400 == 0 || year % 4 == 0 && year % 100 != 0;
    }



}
