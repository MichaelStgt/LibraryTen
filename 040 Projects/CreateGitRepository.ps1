param(
    [string]$RepositoryRoot = "C:\Repos\040 MauiNet10\LibraryTen",
    [string]$RepositoryName = "LibraryTen",
    [string]$GitHubOwner = "MichaelStgt",
    [switch]$CreateGitHubRepoWithGh,
    [switch]$Private
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

Write-Host "Repository root: $RepositoryRoot" -ForegroundColor Cyan

if (-not (Test-Path $RepositoryRoot)) {
    throw "Repository root does not exist: $RepositoryRoot"
}

Set-Location $RepositoryRoot

$nestedGitPath = Join-Path $RepositoryRoot "040 Projects\.git"
if (Test-Path $nestedGitPath) {
    Write-Host "Removing nested Git repository: $nestedGitPath" -ForegroundColor Yellow
    Remove-Item $nestedGitPath -Recurse -Force
}

$gitIgnoreContent = @'
# Build output
[Bb]in/
[Oo]bj/
**/[Bb]in/
**/[Oo]bj/

# Visual Studio
.vs/
*.user
*.suo

# Test results
TestResults/
'@

Set-Content -Path ".gitignore" -Value $gitIgnoreContent -Encoding UTF8
Write-Host "Created .gitignore" -ForegroundColor Green

if (-not (Test-Path ".git")) {
    git init
}

git branch -M main

# Remove already tracked ignored files from index if needed
git rm -r --cached . 2>$null | Out-Null

git add .
git status

try {
    git commit -m "Initial commit"
}
catch {
    Write-Host "Initial commit may already exist, or Git identity may be missing." -ForegroundColor Yellow
    Write-Host "If needed, run:" -ForegroundColor Yellow
    Write-Host 'git config --global user.name "MichaelStgt"' -ForegroundColor Yellow
    Write-Host 'git config --global user.email "your-email@example.com"' -ForegroundColor Yellow
}

$repoUrl = "https://github.com/$GitHubOwner/$RepositoryName.git"

if ($CreateGitHubRepoWithGh) {
    $ghCommand = Get-Command gh -ErrorAction SilentlyContinue
    if (-not $ghCommand) {
        throw "GitHub CLI 'gh' is not installed. Install it or create the repository manually in the browser."
    }

    $visibility = if ($Private) { "--private" } else { "--public" }

    Write-Host "Creating GitHub repository with GitHub CLI..." -ForegroundColor Cyan
    gh repo create "$GitHubOwner/$RepositoryName" $visibility --source . --remote origin --push
}
else {
    Write-Host ""
    Write-Host "IMPORTANT:" -ForegroundColor Yellow
    Write-Host "Create an EMPTY repository in the browser first:" -ForegroundColor Yellow
    Write-Host "https://github.com/new" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Owner: $GitHubOwner" -ForegroundColor Yellow
    Write-Host "Repository Name: $RepositoryName" -ForegroundColor Yellow
    Write-Host "Do NOT add README, .gitignore, or license." -ForegroundColor Yellow
    Write-Host ""

    git remote remove origin 2>$null
    git remote add origin $repoUrl
    git remote -v

    Write-Host ""
    Write-Host "When the empty GitHub repository exists, run:" -ForegroundColor Green
    Write-Host "git push -u origin main" -ForegroundColor Green
}