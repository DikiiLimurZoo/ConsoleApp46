
using SchoolerStudents.Models;
using System;
using System.Reflection.Metadata;

User Currentuser = new User();

List<Students> students = InitialStudents(new List<Students>());
List<Teacher> teachers = InitialTeachers(new List<Teacher>());
List<User> users = InitialUsers(new List<User>());



static void Main()
{
    


}
static void Register(List<User>users ,List<Group> group)
{
    Console.WriteLine("-=-=-=Добро пожаловать в РЕГИСТРАЦИЮ-=--=--==-");
    Console.WriteLine("Выберите роль пользователя:(0-учитель,1-Ученик");
    int user_role_choice=int.Parse(Console.ReadLine());
    Students new_student = new Students();
    Teacher new_teacher = new Teacher();
    users.Add(teacher);
    users.Add(new_student);
    return users;
}

static List<Students> InitialStudents(List<Students> students)
{
    Students s1 = new Students("кот", "котов", "котович", DateTime.Parse("23.06.2010"), true);

    Students s2 = new Students("собака", "собакова", "собаковна", DateTime.Parse("21.04.2010"), false);

    students.Add(s1);
    students.Add(s2);

    return users;
}

static List<Teacher> InitialTeachers(List<Teacher> teachers)
{
    List<string> academs_01 = new List<string>() { "Физика", "Информатика" };
    List<string> academs_02 = new List<string>() { "Алгебра", "Геометрия" };
    Teacher t1 = new Teacher(0,"Лариса", "Ароновна", "Никонова", academs_01);
    Teacher t2 = new Teacher(1,"Камиль", "Марсович", "Галиев", academs_02);

    teachers.Add(t1);
    teachers.Add(t2);
    return teachers;
}

static List<User> InitialUsers(List<User> users)
{
    User u1 = new User(0,"1111", "1111", true);
    User u2 = new User(1,"7777", "7777", false);
    User u3 = new User(2,"4444", "4444", false);
    users.Add(u1);
    users.Add(u2);
    users.Add(u3);
    return users;
}