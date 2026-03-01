open System

// Функция проверки наличия цифры в числе
let rec isDigitInNumber number digit =
    let absNumber = abs number  // Работаем с модулем числа для корректной обработки отрицательных
    if absNumber <= 0 then
        false
    elif absNumber % 10 = digit then
        true  // Последняя цифра совпадает с искомой
    else
        isDigitInNumber (absNumber / 10) digit // Рекурсивно проверяем оставшиеся цифры


// Функция подсчёта суммы чисел с заданой цифрой
let sumOfNumbers listOfNumbers digit = 
    List.fold (fun acc x ->
        if isDigitInNumber x digit then 
            acc + x
        else 
            acc
    ) 0 listOfNumbers


// Функция проверки ввода
let isValidInput (input: string) : bool =
    match Int32.TryParse(input) with
    | true, number when number >= 0 &&  number <= 9 -> true
    | _ -> false

// Функция ввода 
let rec getValidInput () =
    printf "Введите цифру: "
    let input = Console.ReadLine()
    if isValidInput input then
        Int32.Parse(input)  // Возвращаем цифру
    else
        printfn "Неверный ввод. Введите заново"
        getValidInput()  // Рекурсивный вызов
    

[<EntryPoint>] 
let main args =  
    let n = getValidInput()
    let list1 = [142; 20; 456; 120]
    printfn "Начальный список: %A" list1
    let sum = sumOfNumbers list1 n
    printfn "Сумма чисел с цифрой %i = %i:" n sum
    0