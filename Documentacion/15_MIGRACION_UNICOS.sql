                                                         
                                                                      
                                                                  
  
                                                      
                                                                              
                                                       
                                                      
                                                                            

ALTER TABLE usuario
    ADD UNIQUE KEY uq_usuario_correo (correo);

ALTER TABLE estudiante
    ADD UNIQUE KEY uq_estudiante_codigo (codigo_estudiante);

ALTER TABLE curso
    ADD UNIQUE KEY uq_curso_nombre (nombre);
