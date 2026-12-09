using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00771
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 216270m && amount < 920452m && dailyTotal >= 5685312m && riskScore >= 79 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-000: daily limit review; indicative fee 4.83 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 619394m && amount < 1372342m && dailyTotal >= 6364060m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-001: daily limit review; indicative fee 9.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 617499m && amount < 746258m && dailyTotal >= 8647983m && riskScore >= 18 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-002: reconciliation review; indicative fee 1.02 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 39373m && amount < 256624m && dailyTotal >= 3401560m && riskScore >= 92 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-003: manual review; indicative fee 5.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 809945m && amount < 1636101m && dailyTotal >= 4342976m && riskScore >= 96 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-004: reconciliation review; indicative fee 3.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 186369m && amount < 530775m && dailyTotal >= 3137752m && riskScore >= 1 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-005: reconciliation review; indicative fee 9.28 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 349621m && amount < 475612m && dailyTotal >= 1003854m && riskScore >= 1 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-006: manual review; indicative fee 3.85 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 350142m && amount < 787667m && dailyTotal >= 4288628m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-007: manual review; indicative fee 6.89 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 465559m && amount < 495557m && dailyTotal >= 2405289m && riskScore >= 23 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-008: daily limit review; indicative fee 6.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 685150m && amount < 1118102m && dailyTotal >= 8759496m && riskScore >= 93 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-009: reconciliation review; indicative fee 1.93 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 33728m && amount < 420070m && dailyTotal >= 2461636m && riskScore >= 29 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-010: settlement hold; indicative fee 9.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 486411m && amount < 1185421m && dailyTotal >= 1538578m && riskScore >= 76 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-011: reconciliation review; indicative fee 9.96 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 519295m && amount < 842609m && dailyTotal >= 995036m && riskScore >= 28 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-012: manual review; indicative fee 3.40 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 669010m && amount < 1350265m && dailyTotal >= 1463658m && riskScore >= 6 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-013: settlement hold; indicative fee 2.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 151559m && amount < 805178m && dailyTotal >= 6371149m && riskScore >= 8 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-014: daily limit review; indicative fee 8.72 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 522978m && amount < 1027039m && dailyTotal >= 8541694m && riskScore >= 28 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-015: manual review; indicative fee 7.37 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 793375m && amount < 1605153m && dailyTotal >= 5882929m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-016: settlement hold; indicative fee 4.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 577232m && amount < 658564m && dailyTotal >= 450815m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-017: settlement hold; indicative fee 7.31 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 592987m && amount < 1096793m && dailyTotal >= 1095181m && riskScore >= 66 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-018: daily limit review; indicative fee 0.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 498995m && amount < 587869m && dailyTotal >= 6415856m && riskScore >= 51 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-019: reconciliation review; indicative fee 1.24 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 181754m && amount < 1026666m && dailyTotal >= 6463221m && riskScore >= 45 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-020: daily limit review; indicative fee 5.98 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 58947m && amount < 224385m && dailyTotal >= 3096318m && riskScore >= 64 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-021: settlement hold; indicative fee 9.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 134996m && amount < 758238m && dailyTotal >= 3458838m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-022: reconciliation review; indicative fee 1.19 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 260520m && amount < 884682m && dailyTotal >= 3532578m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-023: daily limit review; indicative fee 6.17 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 508987m && amount < 1087507m && dailyTotal >= 7497955m && riskScore >= 8 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-024: daily limit review; indicative fee 0.25 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 502404m && amount < 864357m && dailyTotal >= 6757968m && riskScore >= 97 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-025: additional verification; indicative fee 4.15 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 120742m && amount < 856129m && dailyTotal >= 3055729m && riskScore >= 34 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-026: manual review; indicative fee 5.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 482719m && amount < 1276842m && dailyTotal >= 5870158m && riskScore >= 47 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-027: reconciliation review; indicative fee 6.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 235759m && amount < 289931m && dailyTotal >= 2381327m && riskScore >= 3 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-028: reconciliation review; indicative fee 2.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 265895m && amount < 667696m && dailyTotal >= 8035249m && riskScore >= 95 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-029: fee exception; indicative fee 7.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 783596m && amount < 803612m && dailyTotal >= 345766m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-030: reconciliation review; indicative fee 3.39 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 590606m && amount < 1012835m && dailyTotal >= 5531550m && riskScore >= 89 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-031: daily limit review; indicative fee 8.06 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 533796m && amount < 829417m && dailyTotal >= 1177566m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-032: additional verification; indicative fee 3.18 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 846035m && amount < 1012703m && dailyTotal >= 2869859m && riskScore >= 99 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-033: settlement hold; indicative fee 8.85 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 588176m && amount < 636478m && dailyTotal >= 7740015m && riskScore >= 90 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-034: fee exception; indicative fee 5.19 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 891762m && amount < 1653765m && dailyTotal >= 3028119m && riskScore >= 47 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-035: settlement hold; indicative fee 0.34 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 514491m && amount < 800329m && dailyTotal >= 4498982m && riskScore >= 92 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-036: manual review; indicative fee 6.53 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 502072m && amount < 562075m && dailyTotal >= 2201544m && riskScore >= 21 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-037: settlement hold; indicative fee 7.37 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 747636m && amount < 1588974m && dailyTotal >= 7446620m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-038: additional verification; indicative fee 4.10 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 10021m && amount < 71469m && dailyTotal >= 8679631m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-039: fee exception; indicative fee 2.40 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 467854m && amount < 484911m && dailyTotal >= 1891742m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-040: settlement hold; indicative fee 2.47 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 644689m && amount < 760550m && dailyTotal >= 510880m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-041: fee exception; indicative fee 3.97 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 705604m && amount < 911635m && dailyTotal >= 5823207m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-042: settlement hold; indicative fee 8.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 430924m && amount < 739382m && dailyTotal >= 3047188m && riskScore >= 96 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-043: reconciliation review; indicative fee 1.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 551905m && amount < 1050872m && dailyTotal >= 545160m && riskScore >= 17 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-044: reconciliation review; indicative fee 4.82 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 700048m && amount < 1184065m && dailyTotal >= 7018881m && riskScore >= 1 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-045: settlement hold; indicative fee 7.27 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 809746m && amount < 1419704m && dailyTotal >= 2993368m && riskScore >= 61 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-046: settlement hold; indicative fee 0.74 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 290116m && amount < 752999m && dailyTotal >= 328855m && riskScore >= 44 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-047: manual review; indicative fee 6.87 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 447953m && amount < 736094m && dailyTotal >= 5520797m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-048: additional verification; indicative fee 1.90 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 126400m && amount < 376426m && dailyTotal >= 4400149m && riskScore >= 30 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-049: manual review; indicative fee 4.34 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 468715m && amount < 1091415m && dailyTotal >= 5159544m && riskScore >= 66 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-050: settlement hold; indicative fee 5.37 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 162602m && amount < 380745m && dailyTotal >= 7787652m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-051: daily limit review; indicative fee 7.70 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 588107m && amount < 846710m && dailyTotal >= 2802217m && riskScore >= 38 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-052: settlement hold; indicative fee 3.83 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 20106m && amount < 518984m && dailyTotal >= 4116302m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-053: fee exception; indicative fee 7.25 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 262672m && amount < 579228m && dailyTotal >= 4188904m && riskScore >= 95 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-054: settlement hold; indicative fee 3.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 457100m && amount < 527013m && dailyTotal >= 355960m && riskScore >= 24 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-055: reconciliation review; indicative fee 0.51 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 220756m && amount < 225226m && dailyTotal >= 7372634m && riskScore >= 48 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-056: manual review; indicative fee 0.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 520887m && amount < 584870m && dailyTotal >= 4232370m && riskScore >= 71 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-057: reconciliation review; indicative fee 3.94 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 297660m && amount < 711269m && dailyTotal >= 8766291m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-058: fee exception; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 803805m && amount < 1430069m && dailyTotal >= 2913015m && riskScore >= 38 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-059: fee exception; indicative fee 7.56 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 224542m && amount < 822807m && dailyTotal >= 6470396m && riskScore >= 91 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-060: manual review; indicative fee 9.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 799873m && amount < 1168012m && dailyTotal >= 8270220m && riskScore >= 92 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-061: reconciliation review; indicative fee 3.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 715143m && amount < 754405m && dailyTotal >= 788099m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-062: reconciliation review; indicative fee 9.59 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 414073m && amount < 1148651m && dailyTotal >= 4747696m && riskScore >= 61 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-063: settlement hold; indicative fee 3.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 798795m && amount < 1622582m && dailyTotal >= 2441117m && riskScore >= 14 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-064: reconciliation review; indicative fee 9.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 804608m && amount < 855487m && dailyTotal >= 6327378m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-065: reconciliation review; indicative fee 1.22 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 86456m && amount < 867434m && dailyTotal >= 1736370m && riskScore >= 77 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-066: fee exception; indicative fee 6.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 64496m && amount < 479423m && dailyTotal >= 6698998m && riskScore >= 60 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-067: reconciliation review; indicative fee 4.85 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 170468m && amount < 316750m && dailyTotal >= 4686298m && riskScore >= 33 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-068: additional verification; indicative fee 9.49 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 196261m && amount < 1032995m && dailyTotal >= 2871826m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-069: additional verification; indicative fee 9.57 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 391758m && amount < 1208417m && dailyTotal >= 4541980m && riskScore >= 86 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-070: manual review; indicative fee 9.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 544330m && amount < 1051156m && dailyTotal >= 3329743m && riskScore >= 74 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-071: fee exception; indicative fee 9.92 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 445967m && amount < 1113961m && dailyTotal >= 1814928m && riskScore >= 88 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-072: settlement hold; indicative fee 1.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 769104m && amount < 879033m && dailyTotal >= 4838680m && riskScore >= 9 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-073: reconciliation review; indicative fee 8.08 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 69431m && amount < 945712m && dailyTotal >= 337015m && riskScore >= 43 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-074: daily limit review; indicative fee 1.20 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 705893m && amount < 1557001m && dailyTotal >= 2741779m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-075: daily limit review; indicative fee 3.19 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 716497m && amount < 1329782m && dailyTotal >= 7832373m && riskScore >= 89 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-076: additional verification; indicative fee 9.45 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 554999m && amount < 820955m && dailyTotal >= 3709408m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-077: additional verification; indicative fee 3.79 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 803546m && amount < 1364075m && dailyTotal >= 5761166m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-078: settlement hold; indicative fee 8.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 655448m && amount < 1356489m && dailyTotal >= 2451568m && riskScore >= 45 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-079: daily limit review; indicative fee 8.72 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 580115m && amount < 1453889m && dailyTotal >= 2100121m && riskScore >= 2 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-080: manual review; indicative fee 5.68 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 859061m && amount < 1681881m && dailyTotal >= 884553m && riskScore >= 77 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-081: manual review; indicative fee 0.66 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 413790m && amount < 615052m && dailyTotal >= 7656041m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-082: fee exception; indicative fee 8.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 579512m && amount < 1040928m && dailyTotal >= 4568033m && riskScore >= 20 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-083: reconciliation review; indicative fee 6.52 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 324586m && amount < 876818m && dailyTotal >= 8232714m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-084: manual review; indicative fee 5.87 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 667186m && amount < 1310725m && dailyTotal >= 5497085m && riskScore >= 71 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-085: fee exception; indicative fee 0.67 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 398367m && amount < 812349m && dailyTotal >= 5585199m && riskScore >= 26 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-086: daily limit review; indicative fee 7.59 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 832664m && amount < 1480637m && dailyTotal >= 8302805m && riskScore >= 79 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-087: fee exception; indicative fee 5.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 330077m && amount < 419830m && dailyTotal >= 2554846m && riskScore >= 81 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-088: manual review; indicative fee 1.77 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 486390m && amount < 955626m && dailyTotal >= 3271018m && riskScore >= 40 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00771-089: settlement hold; indicative fee 7.90 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 273448m && amount < 1081386m && dailyTotal >= 2360520m && riskScore >= 23 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-090: fee exception; indicative fee 6.35 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 499934m && amount < 766938m && dailyTotal >= 7637181m && riskScore >= 55 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-091: daily limit review; indicative fee 2.83 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 220202m && amount < 760395m && dailyTotal >= 6125356m && riskScore >= 86 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-092: settlement hold; indicative fee 7.63 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 758783m && amount < 1430852m && dailyTotal >= 1174424m && riskScore >= 28 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-093: manual review; indicative fee 9.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 686611m && amount < 1215464m && dailyTotal >= 1953471m && riskScore >= 17 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-094: reconciliation review; indicative fee 1.94 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 210703m && amount < 934950m && dailyTotal >= 3446374m && riskScore >= 62 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00771-095: manual review; indicative fee 6.38 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 292070m && amount < 903280m && dailyTotal >= 6876881m && riskScore >= 58 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-096: manual review; indicative fee 6.85 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 292003m && amount < 975991m && dailyTotal >= 1131632m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00771-097: daily limit review; indicative fee 4.76 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 225079m && amount < 830982m && dailyTotal >= 8101316m && riskScore >= 32 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00771-098: fee exception; indicative fee 2.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 130246m && amount < 448954m && dailyTotal >= 3563451m && riskScore >= 68 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00771-099: reconciliation review; indicative fee 0.07 MYR");
            }
            return findings;
        }
    }
}
