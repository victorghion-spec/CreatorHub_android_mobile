package com.creatorhub

import android.os.Bundle
import androidx.appcompat.app.AppCompatActivity
import androidx.recyclerview.widget.LinearLayoutManager
import com.google.android.material.tabs.TabLayout
import com.creatorhub.databinding.ActivityMainBinding

class MainActivity : AppCompatActivity() {

    private lateinit var binding: ActivityMainBinding
    private var allContent = mutableListOf<Content>()
    private var filteredContent = mutableListOf<Content>()

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        binding = ActivityMainBinding.inflate(layoutInflater)
        setContentView(binding.root)

        // Initialize sample data
        initializeSampleData()

        // Setup RecyclerView
        binding.recyclerView.layoutManager = LinearLayoutManager(this)
        updateAdapter(allContent)

        // Setup Tab Navigation
        binding.tabLayout.addOnTabSelectedListener(object : TabLayout.OnTabSelectedListener {
            override fun onTabSelected(tab: TabLayout.Tab?) {
                when (tab?.position) {
                    0 -> updateAdapter(allContent) // All content
                    1 -> updateAdapter(allContent.filter { it.type == "Filme" }.toMutableList()) // Movies
                    2 -> updateAdapter(allContent.filter { it.type != "Filme" }.toMutableList()) // Games
                }
            }

            override fun onTabUnselected(tab: TabLayout.Tab?) {}
            override fun onTabReselected(tab: TabLayout.Tab?) {}
        })
    }

    private fun initializeSampleData() {
        allContent.apply {
            add(
                Content(
                    id = "1",
                    title = "Meu Primeiro Curta",
                    description = "Um emocionante curta-metragem sobre aventura e descoberta.",
                    thumbnailUrl = "https://via.placeholder.com/300x400?text=Curta+1",
                    type = "Filme",
                    category = "Meus Curtas",
                    contentUrl = "https://www.youtube.com/embed/dQw4w9WgXcQ"
                )
            )
            add(
                Content(
                    id = "2",
                    title = "Jogo de Ação",
                    description = "Um emocionante jogo de ação para Android.",
                    thumbnailUrl = "https://via.placeholder.com/300x400?text=Jogo+1",
                    type = "Jogo Android",
                    category = "Meus Jogos",
                    contentUrl = "https://play.google.com/store/apps"
                )
            )
            add(
                Content(
                    id = "3",
                    title = "Série Episódio 1",
                    description = "O primeiro episódio da minha série original.",
                    thumbnailUrl = "https://via.placeholder.com/300x400?text=Serie+1",
                    type = "Filme",
                    category = "Minha Série",
                    contentUrl = "https://www.youtube.com/embed/dQw4w9WgXcQ"
                )
            )
            add(
                Content(
                    id = "4",
                    title = "Documentário",
                    description = "Um documentário fascinante sobre criatividade.",
                    thumbnailUrl = "https://via.placeholder.com/300x400?text=Doc+1",
                    type = "Filme",
                    category = "Documentários",
                    contentUrl = "https://www.youtube.com/embed/dQw4w9WgXcQ"
                )
            )
            add(
                Content(
                    id = "5",
                    title = "Jogo de Puzzle",
                    description = "Um desafiador jogo de puzzle para Android.",
                    thumbnailUrl = "https://via.placeholder.com/300x400?text=Jogo+2",
                    type = "Jogo Android",
                    category = "Meus Jogos",
                    contentUrl = "https://play.google.com/store/apps"
                )
            )
            add(
                Content(
                    id = "6",
                    title = "Projeto PC",
                    description = "Um RPG épico em desenvolvimento para PC.",
                    thumbnailUrl = "https://via.placeholder.com/300x400?text=PC+Game",
                    type = "Jogo PC",
                    category = "Em Breve",
                    contentUrl = "https://www.youtube.com/embed/dQw4w9WgXcQ"
                )
            )
        }
    }

    private fun updateAdapter(content: MutableList<Content>) {
        val adapter = ContentAdapter(this, content)
        binding.recyclerView.adapter = adapter
    }
}
