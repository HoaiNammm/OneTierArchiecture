using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoApp
{
    public class TodoUI
    {
        private readonly TodoService _service = new();
        
        public void ShowTodos()
        {
            var todos = _service.GetAll();
            Console.WriteLine("=====DANH SACH CONG VIEC=====");
            foreach (var todo in todos)
            {
                Console.WriteLine(todo.ToString());
            }
            if (todos.Count <= 0)
            {
                Console.WriteLine("Chua co cong viec");
            }
        }

        public void ShowMenu()
        {
            Console.WriteLine("\n Chuc nang: ");
            Console.WriteLine("1. Them moi cong viec");
            Console.WriteLine("2. danh dau da hoan thanh");
            Console.WriteLine("3. sua cong viec");
            Console.WriteLine("4. xoa cong viec");
            Console.WriteLine("0. Thoat");
        }

        private void AddTodo()
        {
            Console.WriteLine("Nhap noi dung cong viec: ");
            var input = Console.ReadLine();
            _service.AddTodo(input);
        }

        private void DeleteTodo()
        {
            Console.WriteLine("Nhap id muon xoa: ");
            int id = int.Parse(Console.ReadLine());
            _service.DeleteTodo(id);
        }

        private void ToggleTodo()
        {
            Console.WriteLine("Nhap id cong viec danh dau: ");
            int id = int.Parse(Console.ReadLine());
            _service.ToggleTodo(id);
        }

        private void UpdateTodo()
        {
            Console.WriteLine("Nhap id muon sua: ");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap noi dung moi: ");
            string content = Console.ReadLine();
            _service.UpdateTodo(id, content);
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                ShowTodos();
                ShowMenu();
                Console.WriteLine("Chon: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddTodo(); break;
                    case "2":
                        ToggleTodo(); break;

                    default:
                        Console.WriteLine("Lua chon khong hop le");
                        break;
                }
            }
        }
    }
}
