open System

// Функция заполнение списка из строк
let fillList n = 
    [
    for i in 1..n do
        printf "Введите %i слово: " i 
        let inputString = Console.ReadLine()
        yield inputString
    ]

// Функция проверки ввода
let isValidInput (input: string) : bool =
    match Int32.TryParse(input) with
    | true, number when number >= 0 -> true
    | _ -> false

// Функция ввода 
let rec getValidInput () =
    printf "Введите количество слов: "
    let input = Console.ReadLine()
    if isValidInput input then
        Int32.Parse(input)  // Возвращаем число
    else
        printfn "Неверный ввод. Введите заново"
        getValidInput()  // Рекурсивный вызов

[<EntryPoint>] 
let main args =  
    let n = getValidInput()
    let listOfStrings = fillList n
    let listOfLength = List.map String.length listOfStrings // список из длин строк
    printfn "Список длин строк:"
    printf "%A" listOfLength
    0