ˇ
/Users/emrebozdogan/Desktop/Desktop - Emre MacBook Air/workspace/notgit/internship_homeworks/alan-cevre-hesaplayici/Triangle.cs
	namespace 	"
alan_cevre_hesaplayici
  
;  !
public 
class 
Triangle 
: 
IShape 
{ 
readonly 

double 
sideA 
; 
readonly 

double 
sideB 
; 
readonly 

double 
sideC 
; 
readonly 

double 
height 
; 
public

 
Triangle

	 
(

 
double

 
side

 
,

 
double

 %
height

& ,
)

, -
{ 
sideA 	
=
 
side 
; 
sideB 	
=
 
side 
; 
sideC 	
=
 
side 
; 
this 
. 	
height	 
= 
height 
; 
} 
public 
Triangle	 
( 
double 
	equalSide "
," #
double$ *
diffSide+ 3
,3 4
double5 ;
height< B
)B C
{ 
sideA 	
=
 
	equalSide 
; 
sideB 	
=
 
	equalSide 
; 
sideC 	
=
 
diffSide 
; 
this 
. 	
height	 
= 
height 
; 
} 
public 
Triangle	 
( 
double 
sideA 
, 
double  &
sideB' ,
,, -
double. 4
sideC5 :
,: ;
double< B
heightC I
)I J
{ 
this 
. 	
sideA	 
= 
sideA 
; 
this 
. 	
sideB	 
= 
sideB 
; 
this 
. 	
sideC	 
= 
sideC 
; 
this 
. 	
height	 
= 
height 
; 
}   
public"" 
double""	 
CalculateArea"" 
("" 
)"" 
{## 
return$$ 

($$ 
sideC$$ 
*$$ 
height$$ 
)$$ 
/$$ 
$num$$ 
;$$  
}%% 
public'' 
double''	 
CalculatePerimeter'' "
(''" #
)''# $
{(( 
return)) 

sideA)) 
+)) 
sideB)) 
+)) 
sideC))  
;))  !
}** 
}++ ú
}/Users/emrebozdogan/Desktop/Desktop - Emre MacBook Air/workspace/notgit/internship_homeworks/alan-cevre-hesaplayici/Square.cs
	namespace 	"
alan_cevre_hesaplayici
  
;  !
public 
class 
Square 
( 
double 
side 
)  
:! "
IShape# )
{ 
readonly 

double 
side 
= 
side 
; 
public 
double	 
CalculateArea 
( 
) 
{		 
return

 

side

 
*

 
side

 
;

 
} 
public 
double	 
CalculatePerimeter "
(" #
)# $
{ 
return 

side 
* 
$num 
; 
} 
} ∞	
Ä/Users/emrebozdogan/Desktop/Desktop - Emre MacBook Air/workspace/notgit/internship_homeworks/alan-cevre-hesaplayici/Rectangle.cs
	namespace 	"
alan_cevre_hesaplayici
  
;  !
public 
class 
	Rectangle 
( 
double 
longSide &
,& '
double( .
	shortSide/ 8
)8 9
:: ;
IShape< B
{ 
readonly 

double 
longSide 
= 
longSide %
;% &
readonly 

double 
	shortSide 
= 
	shortSide '
;' (
public		 
double			 
CalculateArea		 
(		 
)		 
{

 
return 

longSide 
* 
	shortSide 
;  
} 
public 
double	 
CalculatePerimeter "
(" #
)# $
{ 
return 

( 
longSide 
+ 
	shortSide  
)  !
*" #
$num$ %
;% &
} 
}  ?
~/Users/emrebozdogan/Desktop/Desktop - Emre MacBook Air/workspace/notgit/internship_homeworks/alan-cevre-hesaplayici/Program.cs
Console 
. 
	WriteLine 
( 
$str @
)@ A
;A B
bool 
isProgramRunning 
= 
true 
; 
while 
( 
isProgramRunning 
) 
{ 
string		 
startingInput			 
=		 
InputHelper		 $
.		$ %
GetValidMenuOption		% 7
(		7 8
$str		8 g
,		g h
$str		i l
,		l m
$str		n q
)		q r
;		r s
switch 
(	 

startingInput
 
) 
{ 
case 
$str	 
: 
string 
calculateOption 
= 
InputHelper *
.* +
GetValidMenuOption+ =
(= >
$str> a
,a b
$strc f
,f g
$strh k
)k l
;l m
string 
shapeToCalculate 
= 
InputHelper  +
.+ ,
GetValidMenuOption, >
(> ?
$str? z
,z {
$str| 
,	 Ä
$str
Å Ñ
,
Ñ Ö
$str
Ü â
,
â ä
$str
ã é
)
é è
;
è ê
IShape 
? 
shape 
= 
null 
; 
switch 
( 
shapeToCalculate 
) 
{ 
case 
$str 
: 
string
 
triangleType 
= 
InputHelper  +
.+ ,
GetValidMenuOption, >
(> ?
$str	? ñ
,
ñ ó
$str
ò õ
,
õ ú
$str
ù †
,
† °
$str
¢ •
)
• ¶
;
¶ ß
double
 
triangleHeight 
=  !
$num" #
;# $
switch
 
( 
triangleType 
) 
{
 
case 
$str 
: 
double #
equiletarelTriangleSide ,
=- .
InputHelper/ :
.: ;
GetValidDouble; I
(I J
$strJ |
)| }
;} ~
if   
(   
calculateOption   !
==  " $
$str  % (
)  ( )
{!! 
triangleHeight"" 
=""  
InputHelper""! ,
."", -
GetValidDouble""- ;
(""; <
$str""< d
)""d e
;""e f
}## 
shape%% 
=%% 
new%% 
Triangle%% "
(%%" ##
equiletarelTriangleSide%%# :
,%%: ;
triangleHeight%%< J
)%%J K
;%%K L
break'' 
;'' 
case(( 
$str(( 
:(( 
double)) "
isoscelesTriangleSideA)) +
=)), -
InputHelper)). 9
.))9 :
GetValidDouble)): H
())H I
$str))I ~
)))~ 
;	)) Ä
double** "
isoscelesTriangleSideB** +
=**, -
InputHelper**. 9
.**9 :
GetValidDouble**: H
(**H I
$str	**I Ç
)
**Ç É
;
**É Ñ
if,, 
(,, 
calculateOption,, !
==,," $
$str,,% (
),,( )
{-- 
triangleHeight.. 
=..  
InputHelper..! ,
..., -
GetValidDouble..- ;
(..; <
$str..< b
)..b c
;..c d
}// 
shape11 
=11 
new11 
Triangle11 "
(11" #"
isoscelesTriangleSideA11# 9
,119 :"
isoscelesTriangleSideB11; Q
,11Q R
triangleHeight11S a
)11a b
;11b c
break33 
;33 
case44 
$str44 
:44 
double55  
scaleneTriangleSideA55 )
=55* +
InputHelper55, 7
.557 8
GetValidDouble558 F
(55F G
$str55G u
)55u v
;55v w
double66  
scaleneTriangleSideB66 )
=66* +
InputHelper66, 7
.667 8
GetValidDouble668 F
(66F G
$str66G v
)66v w
;66w x
double77  
scaleneTriangleSideC77 )
=77* +
InputHelper77, 7
.777 8
GetValidDouble778 F
(77F G
$str	77G é
)
77é è
;
77è ê
if99 
(99 
calculateOption99 !
==99" $
$str99% (
)99( )
{:: 
triangleHeight;; 
=;;  
InputHelper;;! ,
.;;, -
GetValidDouble;;- ;
(;;; <
$str;;< `
);;` a
;;;a b
}<< 
shape>> 
=>> 
new>> 
Triangle>> "
(>>" # 
scaleneTriangleSideA>># 7
,>>7 8 
scaleneTriangleSideB>>9 M
,>>M N 
scaleneTriangleSideC>>O c
,>>c d
triangleHeight>>e s
)>>s t
;>>t u
break@@ 
;@@ 
}AA
 
breakBB
 
;BB 
caseCC 
$strCC 
:CC 
doubleDD
 

squareSideDD 
=DD 
InputHelperDD )
.DD) *
GetValidDoubleDD* 8
(DD8 9
$strDD9 a
)DDa b
;DDb c
shapeEE
 
=EE 
newEE 
SquareEE 
(EE 

squareSideEE '
)EE' (
;EE( )
breakFF
 
;FF 
caseGG 
$strGG 
:GG 
doubleHH
 
rectangleLongSideHH "
=HH# $
InputHelperHH% 0
.HH0 1
GetValidDoubleHH1 ?
(HH? @
$strHH@ n
)HHn o
;HHo p
doubleII
 
rectangleShortSideII #
=II$ %
InputHelperII& 1
.II1 2
GetValidDoubleII2 @
(II@ A
$strIIA p
)IIp q
;IIq r
shapeJJ
 
=JJ 
newJJ 
	RectangleJJ 
(JJ  
rectangleLongSideJJ  1
,JJ1 2
rectangleShortSideJJ3 E
)JJE F
;JJF G
breakKK
 
;KK 
caseLL 
$strLL 
:LL 
doubleMM
 
radiusMM 
=MM 
InputHelperMM %
.MM% &
GetValidDoubleMM& 4
(MM4 5
$strMM5 Q
)MMQ R
;MMR S
shapeNN
 
=NN 
newNN 
CircleNN 
(NN 
radiusNN #
)NN# $
;NN$ %
breakOO
 
;OO 
}PP 
ifRR 
(RR	 

calculateOptionRR
 
==RR 
$strRR  
)RR  !
{SS 
ConsoleTT 
.TT 
	WriteLineTT 
(TT 
$"TT 
$strTT "
{TT" #
shapeTT# (
!TT( )
.TT) *
CalculateAreaTT* 7
(TT7 8
)TT8 9
}TT9 :
"TT: ;
)TT; <
;TT< =
}UU 
elseVV 

ifVV 
(VV 
calculateOptionVV 
==VV !
$strVV" %
)VV% &
{WW 
ConsoleXX 
.XX 
	WriteLineXX 
(XX 
$"XX 
$strXX '
{XX' (
shapeXX( -
!XX- .
.XX. /
CalculatePerimeterXX/ A
(XXA B
)XXB C
}XXC D
"XXD E
)XXE F
;XXF G
}YY 
breakZZ 
;ZZ 
case[[ 
$str[[	 
:[[ 
Console\\ 
.\\ 
	WriteLine\\ 
(\\ 
$str\\ ,
)\\, -
;\\- .
isProgramRunning]] 
=]] 
false]] 
;]] 
break^^ 
;^^ 
}__ 
}`` É
}/Users/emrebozdogan/Desktop/Desktop - Emre MacBook Air/workspace/notgit/internship_homeworks/alan-cevre-hesaplayici/IShape.cs
	namespace 	"
alan_cevre_hesaplayici
  
;  !
public 
	interface 
IShape 
{ 
public 
double	 
CalculateArea 
( 
) 
;  
public 
double	 
CalculatePerimeter "
(" #
)# $
;$ %
} ‚
Ç/Users/emrebozdogan/Desktop/Desktop - Emre MacBook Air/workspace/notgit/internship_homeworks/alan-cevre-hesaplayici/InputHelper.cs
	namespace 	"
alan_cevre_hesaplayici
  
;  !
public 
static 
class 
InputHelper 
{ 
public 
static	 
double 
GetValidDouble %
(% &
string& ,
message- 4
)4 5
{ 
Console 
. 
	WriteLine 
( 
message 
) 
; 
while 	
(
 
true 
) 
{		 
String

 
?

 
input

 
=

 
Console

 
.

 
ReadLine

 &
(

& '
)

' (
;

( )
if 
(	 

input
 
!= 
null 
) 
{ 
if 

( 
double 
. 
TryParse 
( 
input !
,! "
out# &
double' -
result. 4
)4 5
)5 6
{ 	
if
 
( 
result 
> 
$num 
) 
{
 
return 
result 
; 
}
 
else
 
{
 
Console 
. 
	WriteLine 
( 
$str a
)a b
;b c
}
 
} 	
else 
{ 	
Console
 
. 
	WriteLine 
( 
$str W
)W X
;X Y
} 	
} 
} 
} 
public   
static  	 
string   
GetValidMenuOption   )
(  ) *
string  * 0
message  1 8
,  8 9
params  : @
string  A G
[  G H
]  H I
validOptions  J V
)  V W
{!! 
Console"" 
."" 
	WriteLine"" 
("" 
message"" 
)"" 
;"" 
while## 	
(##
 
true## 
)## 
{$$ 
String%% 
?%% 
input%% 
=%% 
Console%% 
.%% 
ReadLine%% &
(%%& '
)%%' (
;%%( )
if&& 
(&&	 

input&&
 
!=&& 
null&& 
)&& 
{'' 
if(( 

((( 
validOptions(( 
.(( 
Contains(( !
(((! "
input((" '
)((' (
)((( )
{)) 	
return**
 
input** 
;** 
}++ 	
else,, 
{-- 	
Console..
 
... 
	WriteLine.. 
(.. 
$str.. N
)..N O
;..O P
}// 	
}00 
}11 
}22 
}33 ƒ

}/Users/emrebozdogan/Desktop/Desktop - Emre MacBook Air/workspace/notgit/internship_homeworks/alan-cevre-hesaplayici/Circle.cs
	namespace 	"
alan_cevre_hesaplayici
  
;  !
public 
class 
Circle 
: 
IShape 
{ 
readonly 

double 
radius 
; 
const 
double 
pi 
= 
Math 
. 
PI 
; 
public		 
Circle			 
(		 
double		 
radius		 
)		 
{

 
this 
. 	
radius	 
= 
radius 
; 
} 
public 
double	 
CalculateArea 
( 
) 
{ 
return 

pi 
* 
Math 
. 
Pow 
( 
radius 
,  
$num! "
)" #
;# $
} 
public 
double	 
CalculatePerimeter "
(" #
)# $
{ 
return 

$num 
* 
pi 
* 
radius 
; 
} 
} 