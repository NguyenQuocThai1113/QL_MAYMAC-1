#!/usr/bin/env dotnet-script
#r "nuget: BCrypt.Net-Next, 4.0.3"

var password = "123456";
var hash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
Console.WriteLine($"MatKhau goc : {password}");
Console.WriteLine($"BCrypt hash : {hash}");
Console.WriteLine($"Do dai hash : {hash.Length}");

//password = 123456
//BCrypt hash : $2a$12$2rGy5lnIfY8