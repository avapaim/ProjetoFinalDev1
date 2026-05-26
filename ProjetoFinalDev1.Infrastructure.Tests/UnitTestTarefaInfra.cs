using ProjetoFinalDev1.Domain.Entities;
using ProjetoFinalDev1.Domain.Enums;
using ProjetoFinalDev1.Infrastructure.Repositories;

namespace ProjetoFinalDev1.Infrastructure.Tests;

public class UnitTestTarefaInfra
{
    [Fact]
    public async Task Tarefa_ObterTodos()
    {
        var repoTarefaTodos = new TarefaRepository();

        var resultado = await repoTarefaTodos.ObterTodos();

        Assert.NotNull(resultado);
    }

    [Fact]
    public async Task Tarefa_Adicionar()
    {
        ETarefaTipo tipos = ETarefaTipo.Casa | ETarefaTipo.Trabalho;

        TarefaItem tarefa = TarefaItem.Criar(
            0,
            "Título da Tarefa2",
            "Descrição da Tarefa2",
            ETarefaStatus.Pendente,
            tipos,
            DateTime.Now,
            DateTime.Now.AddDays(7)
        );

        var repoTarefaAdd = new TarefaRepository();

        var tarefaInserida = await repoTarefaAdd.Adicionar(tarefa);

        Assert.NotNull(tarefaInserida);
        Assert.True(tarefaInserida.Id > 0);
    }

    [Fact]
    public async Task Tarefa_ObterId_Atualizar()
    {
        ETarefaTipo tipos = ETarefaTipo.Casa | ETarefaTipo.Trabalho;

        TarefaItem tarefa = TarefaItem.Criar(
            0,
            "Tarefa para atualizar",
            "Descrição para atualizar",
            ETarefaStatus.Pendente,
            tipos,
            DateTime.Now,
            DateTime.Now.AddDays(7)
        );

        var repoAdicionar = new TarefaRepository();
        var tarefaInserida = await repoAdicionar.Adicionar(tarefa);

        var repoTarefaBuscaId = new TarefaRepository();
        var tarefaPorId = await repoTarefaBuscaId.ObterPorId(tarefaInserida.Id);

        Assert.NotNull(tarefaPorId);

        var tarefaAtualizada = TarefaItem.Criar(
            tarefaPorId.Id,
            "Título atualizado",
            "Descrição atualizada",
            tarefaPorId.Status,
            tarefaPorId.Tipo,
            tarefaPorId.DataCriacao,
            DateTime.Now.AddDays(20)
        );

        var repoTarefaEdit = new TarefaRepository();

        var resultadoAtualizacao = await repoTarefaEdit.Atualizar(tarefaAtualizada);

        Assert.NotNull(resultadoAtualizacao);
        Assert.Equal("TÍTULO ATUALIZADO", resultadoAtualizacao.Titulo);
        Assert.Equal("Descrição atualizada", resultadoAtualizacao.Descricao);
    }

    [Fact]
    public async Task Tarefa_Excluir_ObterId()
    {
        ETarefaTipo tipos = ETarefaTipo.Casa | ETarefaTipo.Trabalho;

        TarefaItem tarefa = TarefaItem.Criar(
            0,
            "Tarefa para excluir",
            "Descrição para excluir",
            ETarefaStatus.Pendente,
            tipos,
            DateTime.Now,
            DateTime.Now.AddDays(7)
        );

        var repoAdicionar = new TarefaRepository();
        var tarefaInserida = await repoAdicionar.Adicionar(tarefa);

        var repoTarefaExcluir = new TarefaRepository();

        var resultadoExcluir = await repoTarefaExcluir.Excluir(tarefaInserida.Id);

        Assert.True(resultadoExcluir);

        var tarefaExcluida = await repoTarefaExcluir.ObterPorId(tarefaInserida.Id);

        Assert.Null(tarefaExcluida);
    }
}