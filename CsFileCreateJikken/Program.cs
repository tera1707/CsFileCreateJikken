using CsFileCreateJikken.Generated;

Console.OutputEncoding = System.Text.Encoding.UTF8;

foreach (var vegetable in VegetableCatalog.Items)
{
    Console.WriteLine(
        $"{vegetable.Name}: {vegetable.Price}円");
}

// VegetableCatalog クラスは、
// $(ProjectDir)obj\$(Platform)\$(Configuration)\net10.0\Vegetables.g.cs に作成される。
// 作成は、CsFileCreateJikken.csproj から呼ばれる VegetableGenerator.targets に書かれている
// タスク GenerateVegetableSource が行う。
