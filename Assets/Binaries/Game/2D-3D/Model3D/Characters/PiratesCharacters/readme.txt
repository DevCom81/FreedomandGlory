Pour chacun des persos, tu auras :
- Le fichier Blender avec une version 'high-poly' des personnages pour les cinématiques, 
ainsi que le rig qui va avec
- Le ficher FBX à importer dans Unity avec le perso en T-pose
- Un dossier comprenant les textures
- Un fichier blender avec les armes et accessoires séparés.

+ Un addon pour exporter le rig du personnage vers Unity

NOTE : Le fichier Blender a été créé sur la version 4.1.1. L'utiliser sur une autre version risque
de causer des bugs.


NOTE 2 : Pour le rig du personnage, j'ai utilisé l'outil Rigify. Il faudra l'activer dans l'onglet addons 
de Blender pour utiliser le rig correctement. Aussi, ce genre de rig ne fonctionne pas nativement
avec Unity. Il faudra installer un addon qui rend le rig pret pour Unity. 

Tutoiel pour installer un addon : https://www.youtube.com/watch?v=uAVrea_dhEQ

Une fois l'addon installé, il suffira de selectionner le rig, puis d'appuyer 
sur le bouton "prepare for unity" dans l'onglet "armature" du menu d'en bas à droite de Blender.
Si le bouton n'apparait pas, c'est que la procédure est déjà faite.


NOTE 3 : De part la nature du rig, les personnages ne pourront pas être animé dans Unity, il faudra utiliser
le rig créé sur Blender, puis re-exporter le personnage. Il faudra donc :
- selectionner tous les objets enfants de l'objet "rig" un par un, puis enfin selectionner rig.
- cliquer sur fichier/exporter/FBX
- Paramètres à changer : 
	Selected Objects = X ; 
	Transform/Apply scalings = FBX Unit Scale,
	Armature/Only Deform bones = X
	Armature/Add leaf bones = O

NOTE 4 : Une fois le personnage importé dans Unity, il faudra reinitialiser la position, rotation, et scale
modifiée pendant la conversion de Blender à Unity. Pour ça, il faut insérer le perso dans la scène,
aller dans les "enfants" du perso, selectionner "rig", puis mettre :
- position : "0,0,0"
- rotation : "-90,0,0"
- scale : "1,1,1"

NOTE 5 : Lors du premier import dans unity, il faudra créer un materiau qui sera appliqué aux slots du
personnage à partir des textures fournies.

Et le personnage est enfin pret à etre utilisé :)
