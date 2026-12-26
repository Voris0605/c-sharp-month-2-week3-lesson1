// //classtask
// List<string> items = new List<string>(); // 1

// // 2
// items.Add("apple");
// items.Add("banana");
// items.Add("orange");

// // 3
// Console.WriteLine(items.Count);

// // 4
// foreach (string item in items)
// {
//     Console.WriteLine(item);
// }

// // 5
// items.Remove("banana");

// // 6
// Console.WriteLine(items.Contains("apple"));

// // 7
// List<string> copy = new List<string>();
// copy.AddRange(items);

// // 8
// items.Clear();
// items.AddRange(copy); // возвращаем элементы для следующих заданий

// // 9
// items.Insert(0, "grape");

// // 10
// Console.WriteLine(items[2]);
// items.RemoveAt(2);

// // 11
// if (items.Count == 0)
// {
//     Console.WriteLine("Список пустой");
// }
// else
// {
//     Console.WriteLine("Список не пустой");
// }

// // 12
// items.Sort();

// // 13
// items.Reverse();

// // 14
// List<string> newList = new List<string>();
// newList.Add("kiwi");
// newList.Add("avocado");
// items.AddRange(newList);

// // 15
// Console.WriteLine(items.IndexOf("apple"));

// // 16
// for (int i = items.Count - 1; i >= 0; i--)
// {
//     if (items[i].Length > 5)
//     {
//         items.RemoveAt(i);
//     }
// }

// // 17
// int count = 0;
// foreach (string item in items)
// {
//     if (item.StartsWith("a"))
//     {
//         count++;
//     }
// }
// Console.WriteLine(count);

// // 18
// items.Sort();
// items.Reverse();

// // 19
// string text = "";
// foreach (string item in items)
// {
//     if (text != "")
//     {
//         text = text + ", ";
//     }
//     text = text + item;
// }
// Console.WriteLine(text);

//hometask