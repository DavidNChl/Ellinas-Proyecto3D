using UnityEngine;

public interface IMovimientoArana
{
    Vector3 Velocidad { get; }
    bool EstaDetenida { get; }
    bool EstaEnSuelo { get; }
}