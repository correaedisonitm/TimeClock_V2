using System;

// =============================================================================
// CLASE PROGRAM
// Contiene el método Main (punto de entrada del programa) y demuestra el uso
// de la clase Time con ejemplos fijos y entrada interactiva del usuario.
// =============================================================================
class Program
{
    // =========================================================================
    // MÉTODO MAIN
    // Punto de entrada del programa. Se ejecuta automáticamente al iniciar.
    // Contiene dos partes:
    //   1. Demostración automática con valores fijos (requisito del documento)
    //   2. Menú interactivo para que el usuario ingrese sus propios datos
    // =========================================================================
    static void Main(string[] args)
    {
        // ====================================================================
        // ENCABEZADO DEL PROGRAMA
        // ====================================================================
        Console.WriteLine("========================================");
        Console.WriteLine("  PROGRAMA DE MANEJO DE TIEMPOS (TIME)");
        Console.WriteLine("  Taller 01 de POO - Clase Time");
        Console.WriteLine("========================================\n");

        // ====================================================================
        // PARTE 1: DEMOSTRACIÓN CON VALORES FIJOS
        // Esta sección cumple exactamente con lo solicitado en el documento.
        // Crea 5 objetos Time usando los 5 constructores diferentes.
        // ====================================================================

        Console.WriteLine("--- DEMOSTRACIÓN CON VALORES FIJOS ---\n");

        // Constructor 1: Sin parámetros → 00:00:00.000
        Time t1 = new Time();

        // Constructor 2: Solo horas → 05:00:00.000
        Time t2 = new Time(5);

        // Constructor 3: Horas y minutos → 05:10:00.000
        Time t3 = new Time(5, 10);

        // Constructor 4: Horas, minutos y segundos → 05:10:15.000
        Time t4 = new Time(5, 10, 15);

        // Constructor 5: Completo → 05:10:15.500
        Time t5 = new Time(5, 10, 15, 500);

        // Mostrar los objetos creados usando ToString() implícitamente
        Console.WriteLine("Objetos Time creados:");
        Console.WriteLine($"t1 (vacío):           {t1}");
        Console.WriteLine($"t2 (solo hora):       {t2}");
        Console.WriteLine($"t3 (hora:min):        {t3}");
        Console.WriteLine($"t4 (hora:min:seg):    {t4}");
        Console.WriteLine($"t5 (completo):        {t5}");

        // ====================================================================
        // DEMOSTRACIÓN DE ToMilliseconds()
        // Muestra cuántos milisegundos han pasado desde medianoche
        // ====================================================================
        Console.WriteLine("\n--- Milisegundos desde medianoche ---");
        Console.WriteLine($"t1: {t1.ToMilliseconds()} ms");
        Console.WriteLine($"t2: {t2.ToMilliseconds()} ms");
        Console.WriteLine($"t3: {t3.ToMilliseconds()} ms");
        Console.WriteLine($"t4: {t4.ToMilliseconds()} ms");
        Console.WriteLine($"t5: {t5.ToMilliseconds()} ms");

        // ====================================================================
        // DEMOSTRACIÓN DE ToSeconds()
        // Muestra cuántos segundos han pasado desde medianoche
        // ====================================================================
        Console.WriteLine("\n--- Segundos desde medianoche ---");
        Console.WriteLine($"t1: {t1.ToSeconds()} seg");
        Console.WriteLine($"t2: {t2.ToSeconds()} seg");
        Console.WriteLine($"t3: {t3.ToSeconds()} seg");
        Console.WriteLine($"t4: {t4.ToSeconds()} seg");
        Console.WriteLine($"t5: {t5.ToSeconds()} seg");

        // ====================================================================
        // DEMOSTRACIÓN DE ToMinutes()
        // Muestra cuántos minutos han pasado desde medianoche
        // ====================================================================
        Console.WriteLine("\n--- Minutos desde medianoche ---");
        Console.WriteLine($"t1: {t1.ToMinutes()} min");
        Console.WriteLine($"t2: {t2.ToMinutes()} min");
        Console.WriteLine($"t3: {t3.ToMinutes()} min");
        Console.WriteLine($"t4: {t4.ToMinutes()} min");
        Console.WriteLine($"t5: {t5.ToMinutes()} min");

        // ====================================================================
        // DEMOSTRACIÓN DE Add() e IsOtherDay()
        // Suma t3 (05:10:00.000) a cada objeto y verifica si pasa al otro día
        // ====================================================================
        Console.WriteLine("\n--- Sumando t3 a cada objeto ---");

        // Suma t1 + t3 = 00:00:00 + 05:10:00 = 05:10:00 (mismo día)
        Time sum1 = t1.Add(t3);
        Console.WriteLine($"t1 + t3 = {sum1}, ¿Pasa al otro día? {t1.IsOtherDay(t3)}");

        // Suma t2 + t3 = 05:00:00 + 05:10:00 = 10:10:00 (mismo día)
        Time sum2 = t2.Add(t3);
        Console.WriteLine($"t2 + t3 = {sum2}, ¿Pasa al otro día? {t2.IsOtherDay(t3)}");

        // Suma t3 + t3 = 05:10:00 + 05:10:00 = 10:20:00 (mismo día)
        Time sum3 = t3.Add(t3);
        Console.WriteLine($"t3 + t3 = {sum3}, ¿Pasa al otro día? {t3.IsOtherDay(t3)}");

        // Suma t4 + t3 = 05:10:15 + 05:10:00 = 10:20:15 (mismo día)
        Time sum4 = t4.Add(t3);
        Console.WriteLine($"t4 + t3 = {sum4}, ¿Pasa al otro día? {t4.IsOtherDay(t3)}");

        // Suma t5 + t3 = 05:10:15.500 + 05:10:00 = 10:20:15.500 (mismo día)
        Time sum5 = t5.Add(t3);
        Console.WriteLine($"t5 + t3 = {sum5}, ¿Pasa al otro día? {t5.IsOtherDay(t3)}");

        // ====================================================================
        // PARTE 2: ENTRADA INTERACTIVA DEL USUARIO
        // Permite al usuario crear sus propios objetos Time y probar el sistema
        // ====================================================================

        Console.WriteLine("\n\n========================================");
        Console.WriteLine("  INGRESO DE HORAS POR EL USUARIO");
        Console.WriteLine("========================================\n");

        // Variable para controlar el bucle principal
        bool continuar = true;

        // Bucle while: se repite hasta que el usuario elija salir (opción 6)
        while (continuar)
        {
            // try-catch: captura errores para que el programa no se cierre
            try
            {
                // Mostrar menú de opciones
                Console.WriteLine("\n--- Crear nuevo objeto Time ---");
                Console.WriteLine("Seleccione qué constructor usar:");
                Console.WriteLine("1. Sin parámetros (00:00:00.000)");
                Console.WriteLine("2. Solo horas");
                Console.WriteLine("3. Horas y minutos");
                Console.WriteLine("4. Horas, minutos y segundos");
                Console.WriteLine("5. Horas, minutos, segundos y milisegundos");
                Console.WriteLine("6. Salir");
                Console.Write("Opción: ");

                // Leer la opción del usuario desde el teclado
                string opcion = Console.ReadLine();

                // Variable para almacenar el objeto Time creado
                Time tiempoUsuario = null;

                // Estructura switch: ejecuta código diferente según la opción
                switch (opcion)
                {
                    case "1":
                        // Constructor sin parámetros
                        tiempoUsuario = new Time();
                        break;

                    case "2":
                        // Constructor con solo horas
                        Console.Write("Ingrese horas (0-23): ");
                        // int.Parse convierte el texto ingresado a número entero
                        int h2 = int.Parse(Console.ReadLine());
                        tiempoUsuario = new Time(h2);
                        break;

                    case "3":
                        // Constructor con horas y minutos
                        Console.Write("Ingrese horas (0-23): ");
                        int h3 = int.Parse(Console.ReadLine());
                        Console.Write("Ingrese minutos (0-59): ");
                        int m3 = int.Parse(Console.ReadLine());
                        tiempoUsuario = new Time(h3, m3);
                        break;

                    case "4":
                        // Constructor con horas, minutos y segundos
                        Console.Write("Ingrese horas (0-23): ");
                        int h4 = int.Parse(Console.ReadLine());
                        Console.Write("Ingrese minutos (0-59): ");
                        int m4 = int.Parse(Console.ReadLine());
                        Console.Write("Ingrese segundos (0-59): ");
                        int s4 = int.Parse(Console.ReadLine());
                        tiempoUsuario = new Time(h4, m4, s4);
                        break;

                    case "5":
                        // Constructor completo con todos los parámetros
                        Console.Write("Ingrese horas (0-23): ");
                        int h5 = int.Parse(Console.ReadLine());
                        Console.Write("Ingrese minutos (0-59): ");
                        int m5 = int.Parse(Console.ReadLine());
                        Console.Write("Ingrese segundos (0-59): ");
                        int s5 = int.Parse(Console.ReadLine());
                        Console.Write("Ingrese milisegundos (0-999): ");
                        int ms5 = int.Parse(Console.ReadLine());
                        tiempoUsuario = new Time(h5, m5, s5, ms5);
                        break;

                    case "6":
                        // Opción para salir del programa
                        continuar = false;  // Cambia la variable para terminar el while
                        continue;           // Salta al siguiente ciclo (terminará)

                    default:
                        // Si el usuario ingresa cualquier otra cosa
                        Console.WriteLine("Opción no válida.");
                        continue;  // Vuelve al inicio del while
                }

                // ============================================================
                // MOSTRAR INFORMACIÓN DEL TIEMPO CREADO
                // ============================================================
                Console.WriteLine($"\n✓ Tiempo creado: {tiempoUsuario}");
                Console.WriteLine($"  Milisegundos desde medianoche: {tiempoUsuario.ToMilliseconds()}");
                Console.WriteLine($"  Segundos desde medianoche: {tiempoUsuario.ToSeconds()}");
                Console.WriteLine($"  Minutos desde medianoche: {tiempoUsuario.ToMinutes()}");

                // ============================================================
                // OPCIÓN ADICIONAL: SUMAR OTRO TIEMPO
                // ============================================================
                Console.Write("\n¿Desea sumarle otro tiempo? (s/n): ");
                if (Console.ReadLine().ToLower() == "s")
                {
                    Console.WriteLine("\n--- Ingrese el tiempo a sumar ---");
                    Console.Write("Horas: ");
                    int hs = int.Parse(Console.ReadLine());
                    Console.Write("Minutos: ");
                    int ms = int.Parse(Console.ReadLine());
                    Console.Write("Segundos: ");
                    int ss = int.Parse(Console.ReadLine());
                    Console.Write("Milisegundos: ");
                    int mss = int.Parse(Console.ReadLine());

                    // Crear el segundo objeto Time con los datos ingresados
                    Time tiempoSumar = new Time(hs, ms, ss, mss);

                    // Sumar ambos tiempos usando el método Add()
                    Time resultado = tiempoUsuario.Add(tiempoSumar);

                    // Mostrar el resultado de la suma
                    Console.WriteLine($"\n{tiempoUsuario} + {tiempoSumar} = {resultado}");
                    // Verificar si la suma pasa al otro día
                    Console.WriteLine($"¿La suma pasa al otro día? {tiempoUsuario.IsOtherDay(tiempoSumar)}");
                }
            }
            // ================================================================
            // MANEJO DE ERRORES (EXCEPCIONES)
            // ================================================================

            // Captura errores de validación (horas fuera de rango, etc.)
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\n✗ ERROR DE VALIDACIÓN: {ex.Message}");
                Console.WriteLine("La hora no es válida. No se creó el objeto.");
            }

            // Captura errores cuando el usuario no ingresa un número válido
            catch (FormatException)
            {
                Console.WriteLine("\n✗ ERROR DE FORMATO: Debe ingresar un número válido.");
            }

            // Captura cualquier otro error no previsto
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ ERROR INESPERADO: {ex.Message}");
            }

            // Separador visual entre iteraciones
            Console.WriteLine("\n----------------------------------------");
        }

        // ====================================================================
        // FIN DEL PROGRAMA
        // ====================================================================
        Console.WriteLine("\n¡Programa finalizado!");
        Console.WriteLine("Presione cualquier tecla para cerrar...");
        Console.ReadKey();  // Espera a que el usuario presione una tecla
    }
}