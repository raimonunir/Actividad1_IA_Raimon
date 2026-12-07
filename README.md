# Inteligencia Artificial para Videojuegos. Actividad 1. Diseño y evaluación de un sistema de evasión inteligente en un entorno dinámico
### por Raimon Rodríguez Allés

## Introducción: contexto del juego y objetivos del sistema.
El sistema de evasión inteligente que he diseñado representa de forma simplificada el intercambio de oxígeno y dióxido de carbono que tiene lugar en el cuerpo humano. El sistema se centra en la simulación del comportamiento de algunas células.
El sistema está compuesto por 3 tipos de agentes inteligentes: 
- Los glóbulos rojos transportan oxígeno y dióxido de carbono entre los pulmones y el resto del cuerpo. Mantienen una distancia mínima entre ellos.
- Los virus persiguen a los glóbulos rojos y dificultan su trabajo, los glóbulos rojos tratan de huir de los virus sin dejar de intentar de cumplir con su cometido. Los virus huyen de los glóbulos blancos.
- Los glóbulos blancos patrullan y si detectan algún virus le dan caza.

Además el sistema también cuenta con obstáculos estáticos (grasa) y obstáculos dinámicos (plaquetas). Todos los agentes evitan los obstáculos.

El sistema es interactivo ya que permite al usuarios mediante un slider modificar la cantidad de virus presentes en el entorno en tiempo real. Además el sistema estima la cantidad de oxígeno entregado por los glóbulos rojos en ventanas de 20 segundos, lo que permite analizar al jugador cómo la cantidad de virus presentes acaba afectando a la concentración de oxígeno en el cuerpo.

Los objetivos del sistema son conseguir emular el funcionamiento simplificado de un sistema biológico real mediante la combinación de diversos steering behaviors y agentes de IA y servir como herramienta educativa para que alumnos de primaria o secundaria puedan entender algunos mecanismos que tienen lugar en el cuerpo humano.



