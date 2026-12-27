# Set your folder path, desired prefix, and number of digits
$FolderPath = "D:\STORE\BUSINESS\PBS\2026\BodyCultureClubWeb\BodyCultureClubWeb\wwwroot\images\20261226"
$Prefix     = "IMG_"
$Digits     = 4   # 4 creates 0001, 0002; 3 creates 001, 002

# 1. Get all .jpg files sorted by earliest date first
# Note: Change 'CreationTime' to 'LastWriteTime' if your copied files lost their original creation date
$Files = Get-ChildItem -Path $FolderPath -Filter "*.jpeg" -File |
         Sort-Object CreationTime, Name

# 2. First pass: add a temporary prefix to prevent name collisions
$TempFiles = foreach ($File in $Files) {
    $TempName = "__temp__" + [guid]::NewGuid().ToString("N") + $File.Extension
    Rename-Item -LiteralPath $File.FullName -NewName $TempName -PassThru
}

# 3. Second pass: rename sequentially starting from 1
$Counter = 1
foreach ($TempFile in $TempFiles) {
    $Number  = $Counter.ToString("D$Digits")
    $NewName = "$Prefix$Number$($TempFile.Extension.ToLower())"
    
    Rename-Item -LiteralPath $TempFile.FullName -NewName $NewName
    $Counter++
}

Write-Host "Renamed $($Counter - 1) files successfully."
