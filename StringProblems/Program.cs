// See https://aka.ms/new-console-template for more information

using StringProblems;

string s1 = Console.ReadLine();

string s2 = Console.ReadLine();

bool result = StringRotation.IsNonTrivialRotation(s1, s2);

Console.WriteLine((result ? 1 : 0));