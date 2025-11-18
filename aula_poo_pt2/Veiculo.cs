public abstract class Veiculo
{
    public string placa;
    public string chassi;
    public int anoFab;
    public double valorAquisicao;
    public double manutencaoSemestral;
    public abstract double CalcularCustoManutencaoSemestral();

    public virtual double CalcularDepreciacao(double porcetagemAnual)
    {
        int idade = DateTime.Now.Year - anoFab;
        for (int i = 0; i < idade; i++)
        {
            valorAquisicao = valorAquisicao - (valorAquisicao * (porcetagemAnual / 100));
        }
        return valorAquisicao;
    }
}



public class VeiculoPasseio : Veiculo
{
    public override double CalcularCustoManutencaoSemestral()
    {
        double revisaoGeral = 350;
        double trocaOleo = 150;
        manutencaoSemestral = revisaoGeral * trocaOleo;
        return manutencaoSemestral;
    }
}

public class Caminhao : Veiculo
{
    public int quantEixo;

    public override double CalcularCustoManutencaoSemestral()
    {
        double custoFixo = 400;
        double trocaOleo = 400;
        return manutencaoSemestral;
    }
}