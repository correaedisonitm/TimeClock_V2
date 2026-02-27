using System;

// =============================================================================
// CLASE TIME
// Representa un momento específico del día con precisión de milisegundos
// =============================================================================
public class Time
{
    // =========================================================================
    // ATRIBUTOS PRIVADOS (ENCAPSULAMIENTO)
    // Almacenan los componentes de la hora. Son privados para proteger la 
    // integridad de los datos y solo se modifican mediante los constructores
    // =========================================================================
    private int hours;        // Horas: 0-23
    private int minutes;      // Minutos: 0-59
    private int seconds;      // Segundos: 0-59
    private int milliseconds; // Milisegundos: 0-999

    // =========================================================================
    // CONSTRUCTOR 1: Sin parámetros
    // Crea un objeto Time con la hora 00:00:00.000 (medianoche)
    // Se usa cuando no se especifica ningún valor
    // =========================================================================
    public Time()
    {
        hours = 0;
        minutes = 0;
        seconds = 0;
        milliseconds = 0;
        // No se llama a Validate() porque 0,0,0,0 siempre es válido
    }

    // =========================================================================
    // CONSTRUCTOR 2: Solo con horas
    // Crea un objeto Time con las horas especificadas y el resto en cero
    // Ejemplo: new Time(5) → 05:00:00.000
    // =========================================================================
    public Time(int hours)
    {
        this.hours = hours;     // Asigna el parámetro al atributo
        minutes = 0;            // Minutos por defecto: 0
        seconds = 0;            // Segundos por defecto: 0
        milliseconds = 0;       // Milisegundos por defecto: 0
        Validate();             // Verifica que las horas estén en rango 0-23
    }

    // =========================================================================
    // CONSTRUCTOR 3: Con horas y minutos
    // Crea un objeto Time con horas y minutos especificados, segundos y ms en 0
    // Ejemplo: new Time(5, 10) → 05:10:00.000
    // =========================================================================
    public Time(int hours, int minutes)
    {
        this.hours = hours;     // Asigna horas
        this.minutes = minutes; // Asigna minutos
        seconds = 0;            // Segundos por defecto: 0
        milliseconds = 0;       // Milisegundos por defecto: 0
        Validate();             // Verifica horas (0-23) y minutos (0-59)
    }

    // =========================================================================
    // CONSTRUCTOR 4: Con horas, minutos y segundos
    // Crea un objeto Time con horas, minutos y segundos, ms en 0
    // Ejemplo: new Time(5, 10, 15) → 05:10:15.000
    // =========================================================================
    public Time(int hours, int minutes, int seconds)
    {
        this.hours = hours;     // Asigna horas
        this.minutes = minutes; // Asigna minutos
        this.seconds = seconds; // Asigna segundos
        milliseconds = 0;       // Milisegundos por defecto: 0
        Validate();             // Verifica horas, minutos y segundos (0-59)
    }

    // =========================================================================
    // CONSTRUCTOR 5: Con horas, minutos, segundos y milisegundos (COMPLETO)
    // Crea un objeto Time con todos los componentes especificados
    // Ejemplo: new Time(5, 10, 15, 500) → 05:10:15.500
    // =========================================================================
    public Time(int hours, int minutes, int seconds, int milliseconds)
    {
        this.hours = hours;             // Asigna horas
        this.minutes = minutes;         // Asigna minutos
        this.seconds = seconds;         // Asigna segundos
        this.milliseconds = milliseconds; // Asigna milisegundos
        Validate();                     // Verifica todos los rangos
    }

    // =========================================================================
    // MÉTODO PRIVADO: Validate()
    // Verifica que todos los componentes de la hora estén dentro de los 
    // rangos válidos establecidos en los requerimientos.
    // Lanza ArgumentException si algún valor es inválido.
    // =========================================================================
    private void Validate()
    {
        // Verifica que horas esté entre 0 y 23 (formato 24 horas)
        if (hours < 0 || hours > 23)
            throw new ArgumentException($"Las horas deben estar entre 0 y 23. Valor: {hours}");

        // Verifica que minutos esté entre 0 y 59
        if (minutes < 0 || minutes > 59)
            throw new ArgumentException($"Los minutos deben estar entre 0 y 59. Valor: {minutes}");

        // Verifica que segundos esté entre 0 y 59
        if (seconds < 0 || seconds > 59)
            throw new ArgumentException($"Los segundos deben estar entre 0 y 59. Valor: {seconds}");

        // Verifica que milisegundos esté entre 0 y 999
        if (milliseconds < 0 || milliseconds > 999)
            throw new ArgumentException($"Los milisegundos deben estar entre 0 y 999. Valor: {milliseconds}");
    }

    // =========================================================================
    // MÉTODO: ToString() (SOBRESCRITO de Object)
    // Convierte el objeto Time a una cadena de texto en formato legible.
    // Formato: HH:MM:ss.mmm tt (formato NO militar, es decir, 12 horas con AM/PM)
    // Ejemplos: 
    //   - 00:00:00.000 → "12:00:00.000 AM"
    //   - 23:58:34.666 → "11:58:34.666 PM"
    //   - 14:30:00.000 → "02:30:00.000 PM"
    // =========================================================================
    public override string ToString()
    {
        // Primero valida que la hora sea correcta (puede lanzar excepción)
        Validate();

        // Convierte horas de formato 24h a formato 12h
        // 0 horas → 12 AM, 13 horas → 1 PM, etc.
        int displayHour = hours % 12;  // Residuo de dividir entre 12
        if (displayHour == 0) displayHour = 12; // 0 se convierte en 12

        // Determina si es AM (antes del mediodía) o PM (después del mediodía)
        string amPm = hours < 12 ? "AM" : "PM";

        // Retorna la cadena formateada con ceros a la izquierda (:D2, :D3)
        // D2 = 2 dígitos, D3 = 3 dígitos, rellenando con ceros si es necesario
        return $"{displayHour:D2}:{minutes:D2}:{seconds:D2}.{milliseconds:D3} {amPm}";
    }

    // =========================================================================
    // MÉTODO: ToMilliseconds()
    // Calcula cuántos milisegundos han transcurrido desde la medianoche 
    // (00:00:00.000) hasta la hora almacenada en el objeto.
    // Fórmula: (horas × 3.600.000) + (minutos × 60.000) + (segundos × 1.000) + ms
    // Retorna 0 si la hora es inválida (captura la excepción)
    // =========================================================================
    public long ToMilliseconds()
    {
        try
        {
            Validate(); // Verifica validez
            // Convierte todo a milisegundos y suma
            return (long)hours * 3600000 +      // 1 hora = 3.600.000 ms
                   (long)minutes * 60000 +       // 1 minuto = 60.000 ms
                   (long)seconds * 1000 +        // 1 segundo = 1.000 ms
                   milliseconds;                 // Milisegundos directos
        }
        catch
        {
            return 0; // Si hay error de validación, retorna 0
        }
    }

    // =========================================================================
    // MÉTODO: ToSeconds()
    // Calcula cuántos segundos han transcurrido desde la medianoche.
    // Fórmula: (horas × 3.600) + (minutos × 60) + segundos
    // Los milisegundos se ignoran (trunca, no redondea)
    // Retorna 0 si la hora es inválida
    // =========================================================================
    public long ToSeconds()
    {
        try
        {
            Validate();
            return (long)hours * 3600 +     // 1 hora = 3.600 segundos
                   (long)minutes * 60 +      // 1 minuto = 60 segundos
                   seconds;                   // Segundos directos
        }
        catch
        {
            return 0;
        }
    }

    // =========================================================================
    // MÉTODO: ToMinutes()
    // Calcula cuántos minutos han transcurrido desde la medianoche.
    // Fórmula: (horas × 60) + minutos
    // Los segundos y milisegundos se ignoran (trunca)
    // Retorna 0 si la hora es inválida
    // =========================================================================
    public long ToMinutes()
    {
        try
        {
            Validate();
            return (long)hours * 60 + minutes;  // 1 hora = 60 minutos
        }
        catch
        {
            return 0;
        }
    }

    // =========================================================================
    // MÉTODO: IsOtherDay()
    // Determina si al sumar este tiempo con otro, se pasa al día siguiente.
    // Un día tiene 86.400.000 milisegundos (24 × 60 × 60 × 1000).
    // Si la suma de ambos tiempos en ms >= 86.400.000, retorna true.
    // Parámetro: other = otro objeto Time a sumar
    // =========================================================================
    public bool IsOtherDay(Time other)
    {
        // Obtiene el valor en ms de ambos tiempos
        long totalMs1 = this.ToMilliseconds();
        long totalMs2 = other.ToMilliseconds();

        // Suma los milisegundos totales
        long sumMs = totalMs1 + totalMs2;

        // 86400000 ms = 24 horas = 1 día completo
        // Si la suma es mayor o igual, pasa al otro día
        return sumMs >= 86400000;
    }

    // =========================================================================
    // MÉTODO: Add()
    // Suma este tiempo con otro objeto Time y retorna un NUEVO objeto Time
    // con el resultado. Maneja correctamente el desbordamiento (cuando la suma
    // pasa de 24 horas, se queda con el residuo, es decir, la hora del día).
    // Algoritmo:
    //   1. Convierte ambos tiempos a milisegundos
    //   2. Suma los milisegundos
    //   3. Calcula el residuo módulo 86.400.000 (ms en un día)
    //   4. Convierte el resultado de vuelta a horas, minutos, segundos, ms
    // =========================================================================
    public Time Add(Time other)
    {
        // Paso 1: Obtener valores en milisegundos
        long totalMs1 = this.ToMilliseconds();
        long totalMs2 = other.ToMilliseconds();

        // Paso 2: Sumar los milisegundos
        long sumMs = totalMs1 + totalMs2;

        // Paso 3: Calcular el residuo (hora dentro del día actual)
        // El operador % (módulo) da el residuo de la división
        // Ejemplo: 90000000 % 86400000 = 3600000 (1 hora del día siguiente)
        long resultMs = sumMs % 86400000;

        // Paso 4: Convertir milisegundos de vuelta a componentes

        // Calcular horas: dividir entre 3.600.000 y truncar
        int newHours = (int)(resultMs / 3600000);
        // Quitar las horas ya calculadas
        resultMs %= 3600000;  // Quedan los ms sobrantes

        // Calcular minutos: dividir entre 60.000
        int newMinutes = (int)(resultMs / 60000);
        // Quitar los minutos ya calculados
        resultMs %= 60000;    // Quedan los ms sobrantes

        // Calcular segundos: dividir entre 1.000
        int newSeconds = (int)(resultMs / 1000);
        // Lo que queda son los milisegundos
        int newMilliseconds = (int)(resultMs % 1000);

        // Crear y retornar el nuevo objeto Time con los valores calculados
        return new Time(newHours, newMinutes, newSeconds, newMilliseconds);
    }
}