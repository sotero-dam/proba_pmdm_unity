# PMDM UNITY -Sofía Otero
## Proxecto de Roll a Ball con enimigos, como non se indicaba nada no dcouemnto fíxeno en 2D
<img width="678" height="371" alt="image" src="https://github.com/user-attachments/assets/4f3660f9-5616-4ca3-ba68-0522f156e2b3" />

![Grabación 2026-02-20 114732](https://github.com/user-attachments/assets/2f4486dd-010f-4955-a518-49ec789e209f)


## Cuestións do Exame
Movemento da bola 
Movina con ControladorXogador.cs. Utiliza o compoñente Rigidbody para aplicar forzas . Usei rb.AddForce(forza * velocidade) dentro de FixedUpdate, o que fai que a bola responda ás entradas

Detección do choque
Usei OnCollisionEnter para detectar cando o cubo e a bola se tocan. Ao chocar, aparece unha mensaxe na consola.

¿Que variantes se poden usar?

OnTriggerEnter: Se o obxecto ten activada a opción "Is Trigger", a bola atravesará o cubo pero aínda así detectaremos o contacto (útil para zonas de paso).

Distance: En lugar de esperar a un choque , o script calcula a distancia entre os dous obxectos e activa un evento se a distancia é menor a un número determinado.

Raycasting: Lanzar unha especie de raio invisible dende a bola para saber se o cubo está diante antes de tocalo.

## Máquina de Estados do Enimmigo, como funciona a cousa que fixen:
O cadrado actúa como un inimigo que persegue ao xogador. Para iso, useu unha máquina de estados simple no script LoxicaInimigo.cs:

## Estado Lonxe: 
O cubo calcula a distancia co xogador.
 Se a distancia é > 5 unidades, o inimigo está en repouso e non se move. O Debug indica que o estado é "Lonxe".

## Estado Preto: 
Se a distancia é <= 5 unidades, o estado cambia a persecución. 
O cubo usa .MoveTowards para seguir á bola mentres esta se manteña dentro do seu radio de detección.
 O Debug indica que o estado é Perto.

## Estados no xogo amosados no cmd:
<img width="1302" height="571" alt="image" src="https://github.com/user-attachments/assets/85abf888-7772-4c0f-a8a4-02dff5a61528" />
<img width="1213" height="699" alt="image" src="https://github.com/user-attachments/assets/f07b2a73-760b-44ee-90a8-a3e8139d898d" />
