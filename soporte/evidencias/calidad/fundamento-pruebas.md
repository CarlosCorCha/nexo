# Justificación de la estrategia de pruebas



Revisión documental del 29/11/2026. Referencias en APA 7.



La estrategia de Nexo combina pruebas unitarias de reglas aisladas, pruebas de integración con HTTP, Identity y SQLite, y escenarios de aceptación ejecutables. Esta separación concreta el propósito y el entorno de cada prueba, aspectos relevantes en las prácticas industriales de pruebas unitarias (Runeson, 2006). Los escenarios Gherkin expresan ejemplos de comportamiento comprensibles y comprobables; la investigación sobre BDD documenta su uso como especificaciones ejecutables, aunque señala limitaciones en la evidencia industrial disponible (Binamungu & Maro, 2023).



La cobertura se utiliza para localizar código insuficientemente ejercitado y se complementa con análisis de mutación. Una cobertura elevada no implica por sí sola una mayor capacidad de detectar fallos (Inozemtseva & Holmes, 2014), mientras que la detección de mutantes aporta una señal relacionada con la detección de fallos reales en los sistemas estudiados (Just et al., 2014). Los resultados se interpretan dentro de su alcance, con revisión de supervivientes y sin equiparar porcentajes con ausencia de defectos.



Las salidas esperadas se contrastan con los criterios de aceptación y se revisan las comprobaciones, no solo su ejecución. Esta decisión responde al problema del oráculo de pruebas: determinar si el resultado observado es correcto (Barr et al., 2015). Como referente profesional, Martin (2008, cap. 9) aporta recomendaciones sobre pruebas claras y mantenibles. Se distingue el uso de pruebas unitarias de TDD, cuyos efectos sobre calidad y productividad dependen del contexto (Rafique & Mišić, 2013).



## Ampliación verificada del 29 de noviembre de 2026



La ampliación verificada el 29/11/2026 supera 45 casos unitarios, 27 de integración y 6 de aceptación. Sobre el código actual medido, la cobertura es del 93,12 % de líneas y del 88,98 % de ramas. La detección de mutantes alcanza el 96,67 % en configuración y formato horario y el 96,43 % en acceso. Los dos supervivientes equivalentes se conservan en la puntuación y se documentan en el registro de resultados.



Estos resultados amplían la evidencia del código de trabajo y no sustituyen los 17 casos ni las capturas de la reproducción histórica del 28/11. El alcance aprobado y los criterios pendientes de reservas, plano e informes se mantienen.



[Registro de resultados y huellas](resultados-20261129.json).



## Referencias



Barr, E. T., Harman, M., McMinn, P., Shahbaz, M., & Yoo, S. (2015). The oracle problem in software testing: A survey. *IEEE Transactions on Software Engineering, 41*(5), 507–525. [https://doi.org/10.1109/TSE.2014.2372785](https://doi.org/10.1109/TSE.2014.2372785)



Binamungu, L. P., & Maro, S. (2023). Behaviour driven development: A systematic mapping study. *Journal of Systems and Software, 203*, Article 111749. [https://doi.org/10.1016/j.jss.2023.111749](https://doi.org/10.1016/j.jss.2023.111749)



Inozemtseva, L., & Holmes, R. (2014). Coverage is not strongly correlated with test suite effectiveness. In *Proceedings of the 36th International Conference on Software Engineering* (pp. 435–445). Association for Computing Machinery. [https://doi.org/10.1145/2568225.2568271](https://doi.org/10.1145/2568225.2568271)



Just, R., Jalali, D., Inozemtseva, L., Ernst, M. D., Holmes, R., & Fraser, G. (2014). Are mutants a valid substitute for real faults in software testing? In *Proceedings of the 22nd ACM SIGSOFT International Symposium on Foundations of Software Engineering* (pp. 654–665). Association for Computing Machinery. [https://doi.org/10.1145/2635868.2635929](https://doi.org/10.1145/2635868.2635929)



Martin, R. C. (2008). *Clean code: A handbook of agile software craftsmanship*. Prentice Hall.



Rafique, Y., & Mišić, V. B. (2013). The effects of test-driven development on external quality and productivity: A meta-analysis. *IEEE Transactions on Software Engineering, 39*(6), 835–856. [https://doi.org/10.1109/TSE.2012.28](https://doi.org/10.1109/TSE.2012.28)



Runeson, P. (2006). A survey of unit testing practices. *IEEE Software, 23*(4), 22–29. [https://doi.org/10.1109/MS.2006.91](https://doi.org/10.1109/MS.2006.91)

