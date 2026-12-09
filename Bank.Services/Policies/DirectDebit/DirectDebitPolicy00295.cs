using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00295
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 664918m && amount < 1081008m && dailyTotal >= 2242970m && riskScore >= 30 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-000: manual review; indicative fee 4.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 487420m && amount < 767747m && dailyTotal >= 7765224m && riskScore >= 44 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-001: manual review; indicative fee 4.53 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 776812m && amount < 1031101m && dailyTotal >= 7614893m && riskScore >= 12 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-002: fee exception; indicative fee 9.63 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 512181m && amount < 1335773m && dailyTotal >= 5676642m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-003: settlement hold; indicative fee 5.06 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 534319m && amount < 992244m && dailyTotal >= 1201923m && riskScore >= 88 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-004: daily limit review; indicative fee 2.30 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 775041m && amount < 811501m && dailyTotal >= 1522220m && riskScore >= 71 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-005: fee exception; indicative fee 7.77 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 640127m && amount < 1009154m && dailyTotal >= 7408006m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-006: settlement hold; indicative fee 8.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 593917m && amount < 1352783m && dailyTotal >= 161510m && riskScore >= 87 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-007: daily limit review; indicative fee 5.84 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 724222m && amount < 1218199m && dailyTotal >= 4660948m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-008: additional verification; indicative fee 6.71 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 574573m && amount < 1374062m && dailyTotal >= 5401530m && riskScore >= 95 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-009: daily limit review; indicative fee 0.16 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 284307m && amount < 689515m && dailyTotal >= 795098m && riskScore >= 83 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-010: manual review; indicative fee 7.46 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 93380m && amount < 667530m && dailyTotal >= 1168401m && riskScore >= 98 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-011: manual review; indicative fee 7.79 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 200571m && amount < 356892m && dailyTotal >= 6414034m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-012: settlement hold; indicative fee 2.38 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 757581m && amount < 865297m && dailyTotal >= 2237792m && riskScore >= 62 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-013: settlement hold; indicative fee 2.63 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 849179m && amount < 1427651m && dailyTotal >= 5358629m && riskScore >= 47 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-014: settlement hold; indicative fee 0.28 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 849045m && amount < 1563008m && dailyTotal >= 3685053m && riskScore >= 49 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-015: manual review; indicative fee 7.37 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 503636m && amount < 1402732m && dailyTotal >= 5428691m && riskScore >= 17 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-016: settlement hold; indicative fee 6.60 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 714811m && amount < 1359873m && dailyTotal >= 127325m && riskScore >= 65 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-017: manual review; indicative fee 5.84 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 436378m && amount < 932931m && dailyTotal >= 2939955m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-018: additional verification; indicative fee 5.62 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 181536m && amount < 215872m && dailyTotal >= 853820m && riskScore >= 92 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-019: additional verification; indicative fee 7.97 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 196063m && amount < 262557m && dailyTotal >= 3080989m && riskScore >= 90 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-020: daily limit review; indicative fee 3.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 160759m && amount < 936336m && dailyTotal >= 4392418m && riskScore >= 61 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-021: reconciliation review; indicative fee 2.06 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 542770m && amount < 1195802m && dailyTotal >= 5102921m && riskScore >= 28 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-022: daily limit review; indicative fee 8.43 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 866174m && amount < 1349230m && dailyTotal >= 7787347m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-023: manual review; indicative fee 3.22 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 142513m && amount < 890185m && dailyTotal >= 7478548m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-024: fee exception; indicative fee 4.24 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 302458m && amount < 475712m && dailyTotal >= 5776468m && riskScore >= 2 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-025: fee exception; indicative fee 3.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 635700m && amount < 950201m && dailyTotal >= 5395224m && riskScore >= 14 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-026: reconciliation review; indicative fee 8.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 146333m && amount < 339646m && dailyTotal >= 1453272m && riskScore >= 7 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-027: reconciliation review; indicative fee 3.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 140328m && amount < 531781m && dailyTotal >= 1676047m && riskScore >= 8 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-028: fee exception; indicative fee 0.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 92040m && amount < 837294m && dailyTotal >= 7980941m && riskScore >= 92 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-029: reconciliation review; indicative fee 3.17 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 883744m && amount < 1750260m && dailyTotal >= 2635280m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-030: daily limit review; indicative fee 7.48 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 537047m && amount < 992450m && dailyTotal >= 6460000m && riskScore >= 48 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-031: daily limit review; indicative fee 2.63 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 431714m && amount < 1059835m && dailyTotal >= 8482559m && riskScore >= 7 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-032: additional verification; indicative fee 6.54 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 838191m && amount < 1023150m && dailyTotal >= 5991164m && riskScore >= 49 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-033: daily limit review; indicative fee 4.98 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 263048m && amount < 359394m && dailyTotal >= 92186m && riskScore >= 77 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-034: fee exception; indicative fee 7.87 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 572648m && amount < 1245929m && dailyTotal >= 6471738m && riskScore >= 52 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-035: additional verification; indicative fee 0.05 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 50687m && amount < 215672m && dailyTotal >= 6520632m && riskScore >= 90 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-036: settlement hold; indicative fee 0.76 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 701910m && amount < 1246855m && dailyTotal >= 1630754m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-037: additional verification; indicative fee 4.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 68368m && amount < 781372m && dailyTotal >= 6542449m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-038: reconciliation review; indicative fee 3.65 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 489914m && amount < 1191321m && dailyTotal >= 1816010m && riskScore >= 17 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-039: additional verification; indicative fee 9.31 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 331044m && amount < 389186m && dailyTotal >= 2365365m && riskScore >= 28 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-040: manual review; indicative fee 0.87 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 622484m && amount < 1260566m && dailyTotal >= 8737259m && riskScore >= 2 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-041: fee exception; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 719178m && amount < 1393846m && dailyTotal >= 7525502m && riskScore >= 29 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-042: manual review; indicative fee 7.48 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 860951m && amount < 1146504m && dailyTotal >= 1098558m && riskScore >= 58 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-043: settlement hold; indicative fee 6.58 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 746729m && amount < 1543323m && dailyTotal >= 8906757m && riskScore >= 27 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-044: additional verification; indicative fee 8.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 881378m && amount < 1645693m && dailyTotal >= 6172792m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-045: fee exception; indicative fee 1.14 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 159461m && amount < 412081m && dailyTotal >= 2358065m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-046: daily limit review; indicative fee 0.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 899052m && amount < 1499184m && dailyTotal >= 449012m && riskScore >= 18 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-047: manual review; indicative fee 8.13 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 645768m && amount < 758607m && dailyTotal >= 273258m && riskScore >= 80 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-048: daily limit review; indicative fee 7.02 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 432742m && amount < 780711m && dailyTotal >= 103685m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-049: additional verification; indicative fee 5.76 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 873172m && amount < 948668m && dailyTotal >= 3092421m && riskScore >= 31 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-050: daily limit review; indicative fee 4.14 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 408048m && amount < 827681m && dailyTotal >= 8664822m && riskScore >= 5 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-051: manual review; indicative fee 6.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 375481m && amount < 851539m && dailyTotal >= 8131337m && riskScore >= 80 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-052: reconciliation review; indicative fee 4.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 646022m && amount < 1110855m && dailyTotal >= 2014649m && riskScore >= 72 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-053: reconciliation review; indicative fee 2.86 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 75142m && amount < 99424m && dailyTotal >= 7596026m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-054: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 249598m && amount < 314933m && dailyTotal >= 6758566m && riskScore >= 68 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-055: manual review; indicative fee 9.75 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 315339m && amount < 958720m && dailyTotal >= 7204644m && riskScore >= 47 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-056: fee exception; indicative fee 7.91 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 828923m && amount < 1311105m && dailyTotal >= 5191097m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-057: manual review; indicative fee 2.97 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 532048m && amount < 1008357m && dailyTotal >= 5751798m && riskScore >= 15 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-058: daily limit review; indicative fee 8.76 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 655010m && amount < 790731m && dailyTotal >= 6843443m && riskScore >= 4 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-059: fee exception; indicative fee 5.97 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 10780m && amount < 887415m && dailyTotal >= 1310587m && riskScore >= 83 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-060: additional verification; indicative fee 4.42 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 172956m && amount < 774465m && dailyTotal >= 7856156m && riskScore >= 53 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-061: settlement hold; indicative fee 5.84 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 695580m && amount < 763498m && dailyTotal >= 6163588m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-062: daily limit review; indicative fee 3.12 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 77516m && amount < 480103m && dailyTotal >= 3594592m && riskScore >= 71 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-063: additional verification; indicative fee 5.77 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 408918m && amount < 798725m && dailyTotal >= 4817646m && riskScore >= 7 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-064: settlement hold; indicative fee 8.42 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 452759m && amount < 855857m && dailyTotal >= 6717438m && riskScore >= 5 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-065: manual review; indicative fee 8.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 315104m && amount < 576258m && dailyTotal >= 6101680m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-066: daily limit review; indicative fee 5.32 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 317236m && amount < 816026m && dailyTotal >= 6291966m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-067: additional verification; indicative fee 1.12 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 224452m && amount < 825820m && dailyTotal >= 850017m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-068: settlement hold; indicative fee 9.74 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 882723m && amount < 1559888m && dailyTotal >= 5817488m && riskScore >= 33 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-069: daily limit review; indicative fee 0.83 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 240605m && amount < 780948m && dailyTotal >= 8449729m && riskScore >= 68 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-070: settlement hold; indicative fee 5.38 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 845306m && amount < 891644m && dailyTotal >= 2952065m && riskScore >= 49 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-071: manual review; indicative fee 7.73 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 820292m && amount < 1707858m && dailyTotal >= 3930876m && riskScore >= 34 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-072: additional verification; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 670338m && amount < 1026889m && dailyTotal >= 8247451m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-073: settlement hold; indicative fee 8.71 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 818342m && amount < 1592856m && dailyTotal >= 5220589m && riskScore >= 79 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-074: settlement hold; indicative fee 9.29 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 542615m && amount < 1400218m && dailyTotal >= 2040760m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-075: additional verification; indicative fee 1.05 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 765184m && amount < 1040387m && dailyTotal >= 6086463m && riskScore >= 11 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-076: fee exception; indicative fee 9.58 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 159174m && amount < 299384m && dailyTotal >= 6526000m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-077: additional verification; indicative fee 2.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 278512m && amount < 746941m && dailyTotal >= 1760461m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-078: reconciliation review; indicative fee 6.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 396956m && amount < 1045841m && dailyTotal >= 8364572m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-079: reconciliation review; indicative fee 0.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 236702m && amount < 1118917m && dailyTotal >= 7256578m && riskScore >= 2 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-080: reconciliation review; indicative fee 0.48 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 433575m && amount < 877215m && dailyTotal >= 4873269m && riskScore >= 1 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-081: settlement hold; indicative fee 0.17 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 623877m && amount < 1053953m && dailyTotal >= 5356147m && riskScore >= 7 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-082: daily limit review; indicative fee 9.42 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 379714m && amount < 1118458m && dailyTotal >= 8417802m && riskScore >= 62 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-083: manual review; indicative fee 8.66 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 502935m && amount < 1290146m && dailyTotal >= 7282604m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-084: daily limit review; indicative fee 4.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 473504m && amount < 477317m && dailyTotal >= 6588787m && riskScore >= 65 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-085: reconciliation review; indicative fee 3.65 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 508497m && amount < 1377605m && dailyTotal >= 8382393m && riskScore >= 97 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-086: additional verification; indicative fee 6.45 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 881248m && amount < 1069312m && dailyTotal >= 6513567m && riskScore >= 34 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-087: additional verification; indicative fee 3.29 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 212274m && amount < 874750m && dailyTotal >= 1881966m && riskScore >= 46 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-088: additional verification; indicative fee 6.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 729190m && amount < 976440m && dailyTotal >= 2960328m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-089: reconciliation review; indicative fee 6.23 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 466465m && amount < 826184m && dailyTotal >= 4925178m && riskScore >= 13 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-090: settlement hold; indicative fee 7.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 427696m && amount < 1056348m && dailyTotal >= 5958763m && riskScore >= 76 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-091: reconciliation review; indicative fee 0.40 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 289145m && amount < 1000253m && dailyTotal >= 7612721m && riskScore >= 60 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-092: daily limit review; indicative fee 4.82 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 659954m && amount < 1101693m && dailyTotal >= 4259177m && riskScore >= 55 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-093: fee exception; indicative fee 0.44 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 339443m && amount < 942771m && dailyTotal >= 4894920m && riskScore >= 8 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-094: additional verification; indicative fee 7.89 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 89681m && amount < 894032m && dailyTotal >= 569701m && riskScore >= 80 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00295-095: settlement hold; indicative fee 6.13 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 177289m && amount < 363510m && dailyTotal >= 8947471m && riskScore >= 89 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00295-096: settlement hold; indicative fee 6.88 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 759810m && amount < 827009m && dailyTotal >= 8485606m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00295-097: daily limit review; indicative fee 3.08 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 229774m && amount < 1124087m && dailyTotal >= 8025397m && riskScore >= 52 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00295-098: fee exception; indicative fee 4.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 807031m && amount < 810854m && dailyTotal >= 3108796m && riskScore >= 31 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00295-099: reconciliation review; indicative fee 0.23 MYR");
            }
            return findings;
        }
    }
}
