$ErrorActionPreference='Stop'
$projectRoot=Split-Path (Split-Path (Split-Path (Split-Path $PSScriptRoot)))
$catalogRoot=Join-Path (Split-Path $PSScriptRoot) 'Catalogo'
$entries=[System.Collections.Generic.List[object]]::new()
foreach($row in (Import-Csv 'D:/Shadow_Blender_Study/01_Inventario/Masivo/animaciones_resultados.csv')){
 $excluded=$row.name -eq 'chr_shadow_dwing@ga0140.anm.pxd' -or ![string]::IsNullOrWhiteSpace($row.error)
 $entries.Add([pscustomobject]@{nombre_original=$row.name;alias=$row.id;personaje=if($row.rig -eq 'chr_sonicspin'){'Accesorio compartido'}else{'Shadow'};rig=$row.rig;categoria=$row.category;duracion_segundos='NO COMPROBADO';fps_trabajo=$row.fps_source;root_motion='PENDIENTE';aditiva='PENDIENTE';fuente=$row.blend;fbx=$row.fbx;estado_fuente=$row.status;estado_unity=if($excluded){'EXCLUIDO'}else{'ENCONTRADO; PENDIENTE DE IMPORTACION'};prueba_unity='NO';exclusion=if($excluded){$row.error+' Clip defectuoso: no habilitar'}else{''};fbx_existe=Test-Path -LiteralPath $row.fbx;error_posicion_huesos=$row.max_bone_position_error})
}
foreach($row in (Import-Csv 'D:/Shadow_Blender_Study/01_Inventario/Silver/Silver_animaciones.csv')){
 $entries.Add([pscustomobject]@{nombre_original=$row.nombre_original;alias=$row.nombre_original;personaje='Silver';rig='chr_Silver_HD';categoria=$row.categoria_trabajo;duracion_segundos=$row.duracion_segundos;fps_trabajo=$row.fps_estudio;root_motion=$row.root_motion;aditiva='PENDIENTE';fuente=$row.blend;fbx=$row.fbx_conversion;estado_fuente=$row.estado;estado_unity='ENCONTRADO; PENDIENTE DE IMPORTACION';prueba_unity='NO';exclusion=$row.error;fbx_existe=Test-Path -LiteralPath $row.fbx_conversion;error_posicion_huesos=''})
}
foreach($row in (Import-Csv 'D:/SonicForces_Blender_Study/01_Inventarios/Cobertura_animaciones_final.csv' | Where-Object group -eq 'Infinite')){
 $entries.Add([pscustomobject]@{nombre_original=$row.name;alias=$row.aliases;personaje='Infinite';rig=$row.rig_name;categoria='PENDIENTE DE REVISION';duracion_segundos=$row.duration_seconds;fps_trabajo=$row.study_fps;root_motion='PENDIENTE';aditiva='PENDIENTE';fuente=$row.blend;fbx=$row.exported_fbx;estado_fuente=$row.status;estado_unity='ENCONTRADO; PENDIENTE DE COMPARACION CON RIG EXISTENTE';prueba_unity='NO';exclusion='';fbx_existe=Test-Path -LiteralPath $row.exported_fbx;error_posicion_huesos=''})
}
$entries | Export-Csv (Join-Path $catalogRoot 'acciones.csv') -NoTypeInformation -Encoding utf8
$entries | ConvertTo-Json -Depth 6 | Set-Content (Join-Path $catalogRoot 'acciones.json') -Encoding utf8
$entries | Group-Object personaje,rig | Select-Object Name,Count | ConvertTo-Json | Set-Content (Join-Path $catalogRoot 'recuentos.json') -Encoding utf8
Write-Output "Acciones catalogadas: $($entries.Count); excluidas: $(($entries | Where-Object estado_unity -eq 'EXCLUIDO').Count)"
