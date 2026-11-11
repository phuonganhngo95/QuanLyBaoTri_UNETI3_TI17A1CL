Add-Type -AssemblyName System.Net.Http
$base='http://localhost:5025'
function New-Session([string]$user){
 $h=[Net.Http.HttpClientHandler]::new();$h.UseProxy=$false;$h.AllowAutoRedirect=$false;$h.CookieContainer=[Net.CookieContainer]::new();$c=[Net.Http.HttpClient]::new($h)
 $p=$c.GetAsync("$base/Login").Result;$html=$p.Content.ReadAsStringAsync().Result;$token=[regex]::Match($html,'name="__RequestVerificationToken" type="hidden" value="([^"]+)"').Groups[1].Value
 $f=[Collections.Generic.List[Collections.Generic.KeyValuePair[string,string]]]::new();foreach($pair in @(@('tenDangNhap',$user),@('matKhau','123456'),@('__RequestVerificationToken',$token))){$f.Add([System.Collections.Generic.KeyValuePair[string,string]]::new($pair[0],$pair[1]))}
 $auth=$c.PostAsync("$base/Login/Login",[Net.Http.FormUrlEncodedContent]::new($f)).Result
 return [pscustomobject]@{Client=$c;LoginCode=[int]$auth.StatusCode;Redirect=if($auth.Headers.Location){$auth.Headers.Location.ToString()}else{''}}
}
function Page($session,[string]$url){$r=$session.Client.GetAsync("$base$url").Result;return [pscustomobject]@{Code=[int]$r.StatusCode;Body=$r.Content.ReadAsStringAsync().Result;Loc=if($r.Headers.Location){$r.Headers.Location.ToString()}else{''}}}
function Check([string]$name,[bool]$ok,[string]$details){"$name=$(if($ok){'Đạt'}else{'Chưa đạt'}) $details"}
$d=New-Session 'dieuphoi1';"LOGIN-DieuPhoi=$($d.LoginCode)"
$p1=Page $d '/KetQuaSuaChua?sort=newest&page=1';$p2=Page $d '/KetQuaSuaChua?sort=newest&page=2';$pmax=Page $d '/KetQuaSuaChua?sort=cost-asc&page=9999'
$active1=([regex]::Match($p1.Body,'<li class="page-item active"><a[^>]*>(\d+)</a></li>').Groups[1].Value);$active2=([regex]::Match($p2.Body,'<li class="page-item active"><a[^>]*>(\d+)</a></li>').Groups[1].Value);$activeMax=([regex]::Match($pmax.Body,'<li class="page-item active"><a[^>]*>(\d+)</a></li>').Groups[1].Value)
Check 'KQ-Page1' ($p1.Code -eq 200 -and $active1 -eq '1' -and $p1.Body.Contains('repair-results-pagination')) "HTTP=$($p1.Code) active=$active1"
Check 'KQ-Page2' ($p2.Code -eq 200 -and $active2 -eq '2') "HTTP=$($p2.Code) active=$active2"
Check 'KQ-SortAndClamp' ($pmax.Code -eq 200 -and $activeMax -eq '2' -and $pmax.Body.Contains('sort=cost-asc')) "HTTP=$($pmax.Code) active=$activeMax sort-preserved=$($pmax.Body.Contains('sort=cost-asc'))"
$css=Page $d '/css/ket-qua-sua-chua.css';Check 'KQ-CSS' ($css.Code -eq 200 -and $css.Body.Contains('#91a0af') -and $css.Body.Contains('#eef0f3')) "HTTP=$($css.Code) muted-disabled-colors=$($css.Body.Contains('#91a0af'))"
$sch=Page $d '/LichSuaChua?page=1';$schMax=Page $d '/LichSuaChua?page=9999';$sch1=[regex]::Match($sch.Body,'<li class="page-item active"><a[^>]*>(\d+)</a></li>').Groups[1].Value;$schLast=[regex]::Match($schMax.Body,'<li class="page-item active"><a[^>]*>(\d+)</a></li>').Groups[1].Value
Check 'Lich-Page1' ($sch.Code -eq 200 -and $sch1 -eq '1') "HTTP=$($sch.Code) active=$sch1"
Check 'Lich-PageClamp' ($schMax.Code -eq 200 -and $schLast -match '^\d+$') "HTTP=$($schMax.Code) active=$schLast"
$k=New-Session 'ktv01';$ktvSchedule=Page $k '/LichSuaChua?page=1';$ktvResults=Page $k '/KetQuaSuaChua?sort=newest&page=1'
Check 'KTV-Lich' ($k.LoginCode -eq 302 -and $ktvSchedule.Code -eq 200) "login=$($k.LoginCode) HTTP=$($ktvSchedule.Code)"
Check 'KTV-KetQua' ($k.LoginCode -eq 302 -and $ktvResults.Code -eq 200) "login=$($k.LoginCode) HTTP=$($ktvResults.Code)"
