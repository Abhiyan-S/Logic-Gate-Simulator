using UnityEngine;

public class WireKnob : MonoBehaviour, ISelectable
{
    private Wire inputWire;
    private Wire outputWire;
    public void SetWires(Wire input, Wire output){
        inputWire = input;
        outputWire = output;
    }
    public void move(Vector2 pos){
        transform.position = new Vector3(pos.x, pos.y, -0.1f);
        inputWire.setEndPoint(pos);
        outputWire.setStartPoint(pos);

        inputWire.UpdateCollider();
        outputWire.UpdateCollider();
    }
    public void sendSignal(byte signal){
        outputWire.sendSignal(signal);
    }

    public void Delete(){
        if(outputWire.outputKnob != null){
            inputWire.setEndPoint(outputWire.outputKnob.transform.position);
            outputWire.outputKnob.inputWire = inputWire;
            inputWire.outputKnob = outputWire.outputKnob;
        }
        else if(outputWire.wireOutput != null){
            inputWire.setEndPoint(outputWire.wireOutput.transform.position);
            outputWire.wireOutput.wire = inputWire;
            inputWire.wireOutput = outputWire.wireOutput;
        }
        inputWire.UpdateCollider();
        Destroy(outputWire.gameObject);
        Destroy(gameObject);
    }
}
