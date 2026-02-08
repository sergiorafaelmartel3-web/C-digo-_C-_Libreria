/*
 * Creado por SharpDevelop.
 * Usuario: sergi
 * Fecha: 3/12/2025
 * Hora: 02:09
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace blibioteca
{
      	struct libro{
		public string Titulo;
		public string AutorNombre ;
		public string AutorApellido;
		public string Isbn;
		public int AnioPublicacion;
		public int CantidaPaginas;
		public int CalificacioPopular;
		
		
	}
	
	class Program
	{
		public static void Main(string[] args)
		{
			
			libro [] libros = new libro[5];
			int cantidadLibros=0;
			int opcion;
			
			do{
				Console.WriteLine("");
				Console.WriteLine("seleccione una opción,(o 7 para salir del proceso");
				Console.WriteLine("1-Cargar libros");
				Console.WriteLine("2- Mostrar Promedio de Páginas");
				Console.WriteLine("3-Mostrar libros más extensos");
				Console.WriteLine("4-Mostara el libro más reciente");
				Console.WriteLine("5-Mostrar libros altamentes populares");
				Console.WriteLine("6-Buscar libros por ISBN");
				Console.WriteLine("7-salir del programa");
				Console.WriteLine("");
				Console.WriteLine("");
				opcion=int.Parse(Console.ReadLine());
				
				switch (opcion) {
						case 1 : CargarLibro(libros,ref cantidadLibros);
						break;
						case 2 :mostrarPromediopaginas(libros,ref cantidadLibros);
						break;
					    case 3: mostrarLibrosMasExtensos(libros,ref cantidadLibros);
						break;
						case 4 : mostrarLibrosMasRecientes(libros,ref cantidadLibros);
						break;
					/*	case 5 : mostrarLibrosAltamentesPopulares(libros,ref cantidadLibros);
						break;
						case 6:buscarLibrosPorIsbn(libros,ref cantidadLibros);
						break;*/
						
						
					default:
						
						break;
				}
				
				
			}while(opcion!=7);
			
			
			
			
			
			Console.WriteLine("Hello World!");
			
			// TODO: Implement Functionality Here
			
			Console.Write("Press any key to continue . . . ");
			Console.ReadKey(true);
		}
	
	
	
		static void  CargarLibro(libro [] libros,ref int cantidadLibros) {
			if (cantidadLibros<libros.Length) {
				Console.WriteLine("Nombre del Titulo");
				libros[cantidadLibros].Titulo=Console.ReadLine();
				Console.WriteLine("Nombre del Autor");
				libros[cantidadLibros].AutorNombre=Console.ReadLine();
				Console.WriteLine("Apellido del Autor");
				libros[cantidadLibros].AutorApellido=Console.ReadLine();
				Console.WriteLine("Ingrese el ISBN");
				libros[cantidadLibros].Isbn=Console.ReadLine();
				Console.WriteLine("Ingrese el año de publicación");
				libros[cantidadLibros].AnioPublicacion=int.Parse(Console.ReadLine());
				Console.WriteLine("Cantidad de páginas");
				libros[cantidadLibros].CantidaPaginas=int.Parse(Console.ReadLine());
				Console.WriteLine("Clalificación más popular");
				libros[cantidadLibros].CalificacioPopular=int.Parse(Console.ReadLine());
				cantidadLibros++;
				
			}
			
		}
	
		static void mostrarPromediopaginas(libro[]libros,ref int cantidadLibros){
		
		int sumaPaginas=0;
		
		int promedio;
		
		for (int i = 0; i < cantidadLibros; i++) {
			
			
			sumaPaginas=sumaPaginas+libros[i].CantidaPaginas;
			
	promedio	= sumaPaginas/cantidadLibros;
			
		Console.WriteLine("El promedio de páginas es :{0}",promedio );
		
		}
			
					
		}
		
		static void  mostrarLibrosMasExtensos(libro[]libros,ref int cantidadLibros){
		
			Console.WriteLine("Libros más extensos o de 500 páginas en adelante");
			
			for (int i = 0; i < cantidadLibros; i++) {
				
				if (libros[i].CantidaPaginas>500) {
					Console.WriteLine(libros[i].Titulo);
					
					
				}else if
				
					(libros[i].CantidaPaginas<500) {
					Console.WriteLine(libros[i].Titulo);
				
				}
			}
		
		}
		
		
		static void mostrarLibrosMasRecientes(libro[] libros,ref int cantidadLibros){
		int variableContador=0;
		
		for (int i = 1; i < cantidadLibros; i++) {
			if (libros[variableContador].AnioPublicacion<libros[i].AnioPublicacion) {
				variableContador=i;
			}
		}
		Console.WriteLine("El libro más reciente es:{0}",libros[variableContador].Titulo);
		
		
		}
		
		
	}
}