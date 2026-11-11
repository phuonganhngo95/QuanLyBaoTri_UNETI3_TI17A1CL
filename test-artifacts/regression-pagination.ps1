Add-Type -AssemblyName System.Net.Http
$base='http://localhost:5025'
$h=[Net.Http.HttpClientHandler]::new();$h.UseProxy=$false;$h.AllowAutoRedirect=$false;$h.CookieContainer=[Net.CookieContainer]::new();$c=[Net.Http.HttpClient]::new($h)
$login=$c.GetAsync("$base/Login").Result;$html=$login.Content.ReadAsStringAsync().Result;$token=[regex]::Match($html,'name="__RequestVerificationToken" type="hidden" value="([^"]+)"').Groups[1].Value
$f=[Collections.Generic.List[Collections.Generic.KeyValuePair[string,string]]]::new();foreach($pair in @(@('tenDangNhap','dieuphoi1'),@('matKhau','123456'),@('__RequestVerificationToken',$token))){$f.Add([System.Collections.Generic.KeyValuePair[string,string]]::new($pair[0],$pair[1]))}
$auth=$c.PostAsync("$base/Login/Login",[Net.Http.FormUrlEncodedContent]::new($f)).Result;"LOGIN=$([int]$auth.StatusCode) redirect=$($auth.Headers.Location)"
foreach($url in @('/KetQuaSuaChua?sort=newest&page=1','/KetQuaSuaChua?sort=newest&page=2','/KetQuaSuaChua?sort=cost-asc&page=9999')){
 $r=$c.GetAsync("$base$url").Result;$b=$r.Content.ReadAsStringAsync().Result
 $active=[regex]::Match($b,'<li class="page-item active"><a[^>]*>(\d+)</a></li>').Groups[1].Value
 $hasPager=$b.Contains('repair-results-pagination');$hasFirst=$b.Contains('aria-label="Trang đầu"');$hasSort=$b.Contains('sort=cost-asc')
 "GET=$url HTTP=$([int]$r.StatusCode) active=$active scoped=$hasPager first=$hasFirst sortLink=$hasSort"
}
