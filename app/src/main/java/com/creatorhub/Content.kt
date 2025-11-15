package com.creatorhub

data class Content(
    val id: String,
    val title: String,
    val description: String,
    val thumbnailUrl: String,
    val type: String, // "Filme", "Jogo Android", "Jogo PC"
    val category: String,
    val contentUrl: String
)
