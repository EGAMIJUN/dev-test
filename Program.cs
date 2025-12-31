// 北九州弁BMI計算機
Console.WriteLine("=== BMIチェッカー ver 1.0 ===");

// 1. 身長を入力させる
Console.Write("身長(cm)を教えてくれ: ");
string? heightInput = Console.ReadLine();

// 2. 体重を入力させる
Console.Write("体重(kg)を教えてくれ: ");
string? weightInput = Console.ReadLine();

// 3. 計算する (TryParseでエラー回避もしとるぞ)
if (double.TryParse(heightInput, out double heightCm) && double.TryParse(weightInput, out double weightKg))
{
    // cm を m に変換
    double heightM = heightCm / 100.0;
    
    // BMI計算式: 体重 ÷ (身長m × 身長m)
    double bmi = weightKg / (heightM * heightM);
    
    // 結果表示（小数点第1位まで）
    Console.WriteLine($"\nお前のBMIは... {bmi:F1} や！");

    // 4. 結果によってコメントを変える
    if (bmi < 18.5)
    {
        Console.WriteLine("判定: 痩せすぎ！\nもっと飯食わんか！倒れるぞ！");
    }
    else if (bmi < 25.0)
    {
        Console.WriteLine("判定: 普通体重\nええ感じやな。その調子でキープしろよ。");
    }
    else
    {
        Console.WriteLine("判定: 肥満\nおいおい、ちょっと腹出てきたんやないか？運動せえ！");
    }
}
else
{
    Console.WriteLine("\n数字をちゃんと入れんか！計算できんやろが！");
}