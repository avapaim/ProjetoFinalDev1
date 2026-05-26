using ProjetoFinalDev1.Domain.Entities;
using ProjetoFinalDev1.Domain.Enums;

namespace ProjetoFinalDev1.Domain.Tests;

public class UnitTestTarefaItem
{
    [Fact]
    public void CriarTarefa_Valida_NaoDeveLancarExcecao()
    {
        ETarefaTipo tipos = ETarefaTipo.Casa | ETarefaTipo.Trabalho | ETarefaTipo.Estudo;

        TarefaItem tarefa = TarefaItem.Criar(
            1,
            "Título da Tarefa",
            "Descrição da Tarefa",
            ETarefaStatus.Pendente,
            tipos,
            DateTime.Now,
            DateTime.Now.AddDays(7)
        );

        Assert.NotNull(tarefa);
    }

    [Fact]
    public void CriarTarefa_Invalida_DeveLancarExcecao()
    {
        Assert.Throws<Exception>(() =>
            TarefaItem.Criar(
                1,
                "",
                "Descrição da Tarefa",
                ETarefaStatus.Pendente,
                ETarefaTipo.Casa,
                DateTime.Now,
                DateTime.Now.AddDays(7)
            )
        );
    }

    [Fact]
    public void CriarTarefa_Invalida_StatusInvalido_DeveLancarExcecao()
    {
        Assert.Throws<Exception>(() =>
            TarefaItem.Criar(
                1,
                "Título da Tarefa",
                "Descrição da Tarefa",
                (ETarefaStatus)999,
                ETarefaTipo.Casa,
                DateTime.Now,
                DateTime.Now.AddDays(7)
            )
        );
    }

    [Fact]
    public void CriarTarefa_Valida_VerificarNormalizado()
    {
        TarefaItem tarefa = TarefaItem.Criar(
            1,
            " Título da Tarefa ",
            " Descrição da Tarefa ",
            ETarefaStatus.Pendente,
            ETarefaTipo.Casa,
            DateTime.Now,
            DateTime.Now.AddDays(7)
        );

        Assert.Equal("TÍTULO DA TAREFA", tarefa.Titulo);
        Assert.Equal("Descrição da Tarefa", tarefa.Descricao);
    }

    [Fact]
    public void CriarTarefa_Invalida_DataLimiteMenorDataCriacao_DeveLancarExcecao()
    {
        Assert.Throws<Exception>(() =>
            TarefaItem.Criar(
                1,
                "Título da Tarefa",
                "Descrição da Tarefa",
                ETarefaStatus.Pendente,
                ETarefaTipo.Casa,
                DateTime.Now,
                DateTime.Now.AddDays(-1)
            )
        );
    }

    [Fact]
    public void CriarTarefa_Invalida_VerificarMessageExcecao()
    {
        var exception = Assert.Throws<Exception>(() =>
            TarefaItem.Criar(
                1,
                "",
                "Descrição da Tarefa",
                ETarefaStatus.Pendente,
                ETarefaTipo.Casa,
                DateTime.Now,
                DateTime.Now.AddDays(7)
            )
        );

        Assert.Equal("TITULO_OBRIGATORIO", exception.Message);
    }
}