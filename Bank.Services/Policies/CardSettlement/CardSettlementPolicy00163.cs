using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00163
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 377076m && amount < 436116m && dailyTotal >= 2773205m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-000: manual review; indicative fee 3.55 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 759059m && amount < 1590260m && dailyTotal >= 2500106m && riskScore >= 71 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-001: additional verification; indicative fee 8.22 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 264663m && amount < 293342m && dailyTotal >= 3099496m && riskScore >= 41 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-002: additional verification; indicative fee 2.37 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 877469m && amount < 1424584m && dailyTotal >= 3473549m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-003: daily limit review; indicative fee 8.98 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 113674m && amount < 710579m && dailyTotal >= 8450669m && riskScore >= 31 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-004: additional verification; indicative fee 5.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 555207m && amount < 1267579m && dailyTotal >= 3601061m && riskScore >= 56 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-005: reconciliation review; indicative fee 9.27 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 173379m && amount < 902360m && dailyTotal >= 3473830m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00163-006: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 834460m && amount < 932303m && dailyTotal >= 8956153m && riskScore >= 7 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-007: daily limit review; indicative fee 0.89 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 590512m && amount < 1139261m && dailyTotal >= 5408963m && riskScore >= 72 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-008: fee exception; indicative fee 9.17 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 749771m && amount < 1406507m && dailyTotal >= 8171671m && riskScore >= 49 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-009: manual review; indicative fee 5.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 507683m && amount < 684873m && dailyTotal >= 5410830m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-010: reconciliation review; indicative fee 9.15 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 382489m && amount < 1164055m && dailyTotal >= 8732047m && riskScore >= 34 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-011: daily limit review; indicative fee 8.67 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 394918m && amount < 732442m && dailyTotal >= 5555065m && riskScore >= 31 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-012: daily limit review; indicative fee 6.33 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 275484m && amount < 354789m && dailyTotal >= 3781318m && riskScore >= 80 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-013: settlement hold; indicative fee 7.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 538982m && amount < 1003645m && dailyTotal >= 7225175m && riskScore >= 39 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-014: reconciliation review; indicative fee 2.03 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 778497m && amount < 1669195m && dailyTotal >= 3233953m && riskScore >= 46 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-015: manual review; indicative fee 3.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 758226m && amount < 1016280m && dailyTotal >= 1120900m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-016: reconciliation review; indicative fee 9.52 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 397175m && amount < 1027673m && dailyTotal >= 4344339m && riskScore >= 19 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-017: fee exception; indicative fee 2.38 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 351983m && amount < 984051m && dailyTotal >= 8731944m && riskScore >= 89 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-018: fee exception; indicative fee 0.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 120997m && amount < 730179m && dailyTotal >= 1172331m && riskScore >= 69 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-019: reconciliation review; indicative fee 5.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 702460m && amount < 1413121m && dailyTotal >= 7221285m && riskScore >= 11 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-020: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 332990m && amount < 574249m && dailyTotal >= 1190557m && riskScore >= 22 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-021: settlement hold; indicative fee 6.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 674732m && amount < 993751m && dailyTotal >= 324155m && riskScore >= 70 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-022: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 2363m && amount < 573621m && dailyTotal >= 7500227m && riskScore >= 31 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-023: fee exception; indicative fee 1.21 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 849868m && amount < 1254138m && dailyTotal >= 2380531m && riskScore >= 32 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00163-024: fee exception; indicative fee 0.18 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 395861m && amount < 629324m && dailyTotal >= 7970625m && riskScore >= 25 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-025: daily limit review; indicative fee 3.17 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 691603m && amount < 769819m && dailyTotal >= 1496907m && riskScore >= 27 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-026: fee exception; indicative fee 4.69 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 252927m && amount < 1024397m && dailyTotal >= 5658622m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00163-027: manual review; indicative fee 3.36 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 774245m && amount < 1163332m && dailyTotal >= 674089m && riskScore >= 13 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-028: daily limit review; indicative fee 6.15 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 707320m && amount < 832741m && dailyTotal >= 239281m && riskScore >= 16 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-029: additional verification; indicative fee 5.74 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 392317m && amount < 1158514m && dailyTotal >= 8010401m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-030: manual review; indicative fee 5.74 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 246465m && amount < 1028777m && dailyTotal >= 8947440m && riskScore >= 9 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-031: additional verification; indicative fee 6.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 497138m && amount < 867336m && dailyTotal >= 788114m && riskScore >= 90 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-032: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 897294m && amount < 1675275m && dailyTotal >= 4647667m && riskScore >= 82 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00163-033: manual review; indicative fee 0.34 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 115591m && amount < 463768m && dailyTotal >= 1521561m && riskScore >= 33 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-034: daily limit review; indicative fee 4.90 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 195328m && amount < 757957m && dailyTotal >= 8045136m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-035: settlement hold; indicative fee 6.21 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 376581m && amount < 469812m && dailyTotal >= 5979944m && riskScore >= 41 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-036: settlement hold; indicative fee 5.09 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 734716m && amount < 1237523m && dailyTotal >= 2277281m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-037: manual review; indicative fee 3.96 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 340766m && amount < 485671m && dailyTotal >= 3742249m && riskScore >= 51 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00163-038: daily limit review; indicative fee 7.47 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 370090m && amount < 1261555m && dailyTotal >= 8973120m && riskScore >= 60 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-039: manual review; indicative fee 2.90 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 502409m && amount < 619608m && dailyTotal >= 8845158m && riskScore >= 73 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-040: settlement hold; indicative fee 2.99 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 520048m && amount < 598332m && dailyTotal >= 8151055m && riskScore >= 27 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-041: manual review; indicative fee 8.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 504181m && amount < 717522m && dailyTotal >= 2358349m && riskScore >= 4 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-042: reconciliation review; indicative fee 5.35 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 842092m && amount < 1629961m && dailyTotal >= 3338405m && riskScore >= 56 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-043: fee exception; indicative fee 4.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 92544m && amount < 841798m && dailyTotal >= 6757564m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00163-044: reconciliation review; indicative fee 9.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 506266m && amount < 1176044m && dailyTotal >= 5955273m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-045: reconciliation review; indicative fee 4.21 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 807991m && amount < 1074984m && dailyTotal >= 6477701m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00163-046: settlement hold; indicative fee 3.25 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 207276m && amount < 742052m && dailyTotal >= 4381748m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-047: daily limit review; indicative fee 9.74 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 775299m && amount < 1362954m && dailyTotal >= 7349490m && riskScore >= 75 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-048: settlement hold; indicative fee 0.78 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 720987m && amount < 871485m && dailyTotal >= 3257028m && riskScore >= 36 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-049: manual review; indicative fee 8.61 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 40157m && amount < 607653m && dailyTotal >= 1673713m && riskScore >= 25 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-050: settlement hold; indicative fee 4.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 795352m && amount < 1089701m && dailyTotal >= 2826885m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-051: reconciliation review; indicative fee 3.86 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 326800m && amount < 944421m && dailyTotal >= 2636456m && riskScore >= 50 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00163-052: fee exception; indicative fee 6.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 539333m && amount < 661130m && dailyTotal >= 4134014m && riskScore >= 87 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-053: reconciliation review; indicative fee 3.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 898035m && amount < 1123485m && dailyTotal >= 4483844m && riskScore >= 40 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-054: reconciliation review; indicative fee 3.11 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 324717m && amount < 757132m && dailyTotal >= 5604013m && riskScore >= 23 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-055: daily limit review; indicative fee 4.58 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 569267m && amount < 1390056m && dailyTotal >= 1043506m && riskScore >= 95 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-056: daily limit review; indicative fee 7.02 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 149751m && amount < 568705m && dailyTotal >= 4953167m && riskScore >= 47 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-057: additional verification; indicative fee 6.77 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 203210m && amount < 566231m && dailyTotal >= 8675465m && riskScore >= 1 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-058: fee exception; indicative fee 5.07 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 651973m && amount < 877780m && dailyTotal >= 8648323m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-059: manual review; indicative fee 8.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 590369m && amount < 964497m && dailyTotal >= 5008002m && riskScore >= 15 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-060: reconciliation review; indicative fee 4.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 361069m && amount < 1187425m && dailyTotal >= 2744181m && riskScore >= 14 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-061: reconciliation review; indicative fee 7.20 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 546176m && amount < 1272555m && dailyTotal >= 5576555m && riskScore >= 84 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-062: daily limit review; indicative fee 5.98 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 149413m && amount < 748765m && dailyTotal >= 6983565m && riskScore >= 37 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-063: manual review; indicative fee 1.88 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 440978m && amount < 913210m && dailyTotal >= 286767m && riskScore >= 58 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00163-064: daily limit review; indicative fee 3.96 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 395438m && amount < 966261m && dailyTotal >= 4775074m && riskScore >= 10 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-065: settlement hold; indicative fee 2.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 196160m && amount < 718227m && dailyTotal >= 4792810m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-066: reconciliation review; indicative fee 8.54 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 306889m && amount < 833790m && dailyTotal >= 7614916m && riskScore >= 90 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00163-067: fee exception; indicative fee 2.20 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 169655m && amount < 250392m && dailyTotal >= 8230968m && riskScore >= 8 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00163-068: fee exception; indicative fee 0.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 828831m && amount < 852566m && dailyTotal >= 8636900m && riskScore >= 41 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00163-069: reconciliation review; indicative fee 4.92 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 378617m && amount < 783394m && dailyTotal >= 453840m && riskScore >= 71 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-070: fee exception; indicative fee 3.75 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 44614m && amount < 848212m && dailyTotal >= 7884656m && riskScore >= 59 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-071: additional verification; indicative fee 8.42 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 125265m && amount < 559932m && dailyTotal >= 1632574m && riskScore >= 85 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-072: manual review; indicative fee 7.87 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 853466m && amount < 1616698m && dailyTotal >= 7442330m && riskScore >= 7 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-073: daily limit review; indicative fee 0.28 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 632352m && amount < 1426347m && dailyTotal >= 1201580m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-074: manual review; indicative fee 0.03 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 505809m && amount < 558981m && dailyTotal >= 339482m && riskScore >= 77 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-075: daily limit review; indicative fee 2.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 604731m && amount < 1294791m && dailyTotal >= 4805954m && riskScore >= 33 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-076: reconciliation review; indicative fee 6.03 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 756274m && amount < 836672m && dailyTotal >= 6095532m && riskScore >= 68 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-077: settlement hold; indicative fee 0.97 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 175367m && amount < 429199m && dailyTotal >= 983590m && riskScore >= 27 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-078: daily limit review; indicative fee 1.64 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 204369m && amount < 512729m && dailyTotal >= 3307576m && riskScore >= 9 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-079: daily limit review; indicative fee 2.90 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 366993m && amount < 554514m && dailyTotal >= 7696547m && riskScore >= 25 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-080: additional verification; indicative fee 2.03 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 332386m && amount < 439949m && dailyTotal >= 1319964m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-081: additional verification; indicative fee 5.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 620542m && amount < 1453541m && dailyTotal >= 5685998m && riskScore >= 78 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00163-082: reconciliation review; indicative fee 4.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 172801m && amount < 950079m && dailyTotal >= 8108291m && riskScore >= 37 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-083: additional verification; indicative fee 3.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 289136m && amount < 560393m && dailyTotal >= 6125686m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-084: daily limit review; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 735500m && amount < 1579895m && dailyTotal >= 4950515m && riskScore >= 36 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-085: daily limit review; indicative fee 7.68 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 674515m && amount < 1129095m && dailyTotal >= 6472150m && riskScore >= 20 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00163-086: daily limit review; indicative fee 0.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 563273m && amount < 689296m && dailyTotal >= 3408614m && riskScore >= 46 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-087: reconciliation review; indicative fee 4.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 2792m && amount < 441518m && dailyTotal >= 7722443m && riskScore >= 78 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-088: reconciliation review; indicative fee 0.30 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 609621m && amount < 1378928m && dailyTotal >= 2013408m && riskScore >= 87 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-089: manual review; indicative fee 2.17 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 776882m && amount < 1420455m && dailyTotal >= 6557301m && riskScore >= 20 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-090: additional verification; indicative fee 2.79 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 382204m && amount < 729441m && dailyTotal >= 2837038m && riskScore >= 57 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-091: additional verification; indicative fee 6.62 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 666783m && amount < 1544543m && dailyTotal >= 7139786m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-092: settlement hold; indicative fee 9.04 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 458451m && amount < 1139758m && dailyTotal >= 5299216m && riskScore >= 44 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-093: fee exception; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 506953m && amount < 927004m && dailyTotal >= 1012570m && riskScore >= 45 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00163-094: manual review; indicative fee 5.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 214080m && amount < 295264m && dailyTotal >= 6203229m && riskScore >= 63 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00163-095: fee exception; indicative fee 2.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 419324m && amount < 1267254m && dailyTotal >= 140678m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-096: reconciliation review; indicative fee 1.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 119305m && amount < 459157m && dailyTotal >= 2638955m && riskScore >= 54 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-097: reconciliation review; indicative fee 9.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 133829m && amount < 336355m && dailyTotal >= 8228518m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00163-098: reconciliation review; indicative fee 9.20 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 667270m && amount < 1210774m && dailyTotal >= 355329m && riskScore >= 61 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00163-099: fee exception; indicative fee 3.52 MYR");
            }
            return findings;
        }
    }
}
