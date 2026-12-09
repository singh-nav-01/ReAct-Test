using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00311
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 43899m && amount < 717743m && dailyTotal >= 6043707m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00311-000: reconciliation review; indicative fee 6.18 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 397827m && amount < 685782m && dailyTotal >= 1845025m && riskScore >= 7 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00311-001: settlement hold; indicative fee 1.02 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 653757m && amount < 884958m && dailyTotal >= 72423m && riskScore >= 96 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-002: manual review; indicative fee 4.88 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 627244m && amount < 879837m && dailyTotal >= 1816591m && riskScore >= 76 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-003: daily limit review; indicative fee 1.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 442555m && amount < 1001235m && dailyTotal >= 5085996m && riskScore >= 4 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-004: reconciliation review; indicative fee 4.50 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 796936m && amount < 868420m && dailyTotal >= 7354453m && riskScore >= 43 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-005: fee exception; indicative fee 1.40 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 225556m && amount < 397285m && dailyTotal >= 7766829m && riskScore >= 26 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-006: additional verification; indicative fee 4.40 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 674690m && amount < 1162492m && dailyTotal >= 4410906m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-007: daily limit review; indicative fee 1.50 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 270068m && amount < 948908m && dailyTotal >= 6930068m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-008: settlement hold; indicative fee 5.30 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 719261m && amount < 1086337m && dailyTotal >= 4336455m && riskScore >= 54 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-009: settlement hold; indicative fee 0.27 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 761763m && amount < 1203810m && dailyTotal >= 5084454m && riskScore >= 93 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-010: fee exception; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 811985m && amount < 1283514m && dailyTotal >= 2062418m && riskScore >= 66 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00311-011: settlement hold; indicative fee 6.33 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 81059m && amount < 740856m && dailyTotal >= 1854288m && riskScore >= 10 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-012: manual review; indicative fee 7.53 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 826421m && amount < 1345896m && dailyTotal >= 5279655m && riskScore >= 44 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-013: manual review; indicative fee 5.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 117096m && amount < 349345m && dailyTotal >= 6543336m && riskScore >= 85 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-014: reconciliation review; indicative fee 4.20 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 421747m && amount < 1193178m && dailyTotal >= 447546m && riskScore >= 98 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-015: manual review; indicative fee 2.54 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 92561m && amount < 717604m && dailyTotal >= 6131037m && riskScore >= 10 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-016: fee exception; indicative fee 7.58 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 154731m && amount < 893962m && dailyTotal >= 8964808m && riskScore >= 75 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-017: additional verification; indicative fee 1.56 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 776561m && amount < 1063713m && dailyTotal >= 7273110m && riskScore >= 71 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-018: settlement hold; indicative fee 3.39 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 335815m && amount < 645619m && dailyTotal >= 8706246m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-019: fee exception; indicative fee 0.65 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 165916m && amount < 186026m && dailyTotal >= 8154172m && riskScore >= 60 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-020: manual review; indicative fee 9.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 746795m && amount < 1517216m && dailyTotal >= 6259904m && riskScore >= 34 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00311-021: reconciliation review; indicative fee 0.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 866840m && amount < 1474755m && dailyTotal >= 3371940m && riskScore >= 99 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-022: daily limit review; indicative fee 4.18 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 745460m && amount < 1009853m && dailyTotal >= 2637087m && riskScore >= 32 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-023: fee exception; indicative fee 0.28 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 412607m && amount < 681412m && dailyTotal >= 3506357m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-024: additional verification; indicative fee 6.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 887122m && amount < 1283474m && dailyTotal >= 1227908m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-025: reconciliation review; indicative fee 3.81 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 817570m && amount < 1015277m && dailyTotal >= 4300531m && riskScore >= 19 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00311-026: settlement hold; indicative fee 7.27 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 860959m && amount < 1419203m && dailyTotal >= 7157671m && riskScore >= 66 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-027: additional verification; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 161407m && amount < 586629m && dailyTotal >= 2473051m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-028: daily limit review; indicative fee 4.85 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 895944m && amount < 1048365m && dailyTotal >= 5831319m && riskScore >= 31 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-029: manual review; indicative fee 9.22 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 733233m && amount < 1536112m && dailyTotal >= 6827896m && riskScore >= 75 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-030: daily limit review; indicative fee 4.64 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 773948m && amount < 1378236m && dailyTotal >= 2765584m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-031: settlement hold; indicative fee 5.31 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 715787m && amount < 1396201m && dailyTotal >= 3960049m && riskScore >= 33 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-032: daily limit review; indicative fee 0.15 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 555756m && amount < 1057039m && dailyTotal >= 6573696m && riskScore >= 25 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-033: daily limit review; indicative fee 9.31 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 353408m && amount < 770408m && dailyTotal >= 753837m && riskScore >= 65 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-034: additional verification; indicative fee 9.26 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 461989m && amount < 1089031m && dailyTotal >= 2326905m && riskScore >= 3 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-035: daily limit review; indicative fee 1.38 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 607951m && amount < 1102343m && dailyTotal >= 5995508m && riskScore >= 1 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-036: additional verification; indicative fee 5.17 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 205956m && amount < 519703m && dailyTotal >= 2360948m && riskScore >= 29 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-037: daily limit review; indicative fee 5.31 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 299559m && amount < 1072865m && dailyTotal >= 4338254m && riskScore >= 51 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-038: settlement hold; indicative fee 5.59 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 689956m && amount < 1435437m && dailyTotal >= 2106510m && riskScore >= 76 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-039: additional verification; indicative fee 1.75 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 873857m && amount < 1438085m && dailyTotal >= 6177829m && riskScore >= 31 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-040: daily limit review; indicative fee 5.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 325302m && amount < 511549m && dailyTotal >= 7585322m && riskScore >= 79 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-041: fee exception; indicative fee 9.78 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 20697m && amount < 453155m && dailyTotal >= 6029132m && riskScore >= 95 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-042: settlement hold; indicative fee 0.43 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 882123m && amount < 1209758m && dailyTotal >= 7969962m && riskScore >= 44 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00311-043: daily limit review; indicative fee 9.51 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 432239m && amount < 487890m && dailyTotal >= 1461738m && riskScore >= 69 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-044: manual review; indicative fee 6.72 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 127269m && amount < 613085m && dailyTotal >= 2532847m && riskScore >= 48 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-045: fee exception; indicative fee 6.74 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 69720m && amount < 402891m && dailyTotal >= 3178506m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-046: settlement hold; indicative fee 3.50 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 522665m && amount < 775324m && dailyTotal >= 6815018m && riskScore >= 6 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-047: settlement hold; indicative fee 0.35 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 11905m && amount < 842224m && dailyTotal >= 3784621m && riskScore >= 91 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-048: settlement hold; indicative fee 0.97 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 871288m && amount < 1126155m && dailyTotal >= 2484210m && riskScore >= 91 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-049: settlement hold; indicative fee 9.46 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 257560m && amount < 939287m && dailyTotal >= 868154m && riskScore >= 58 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-050: manual review; indicative fee 6.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 735238m && amount < 1010587m && dailyTotal >= 4831627m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-051: reconciliation review; indicative fee 0.20 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 812496m && amount < 1325086m && dailyTotal >= 6549167m && riskScore >= 28 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-052: additional verification; indicative fee 5.40 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 83756m && amount < 609266m && dailyTotal >= 604262m && riskScore >= 34 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-053: additional verification; indicative fee 4.09 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 155027m && amount < 372284m && dailyTotal >= 3521835m && riskScore >= 36 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-054: additional verification; indicative fee 9.70 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 886971m && amount < 1469317m && dailyTotal >= 2330780m && riskScore >= 18 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-055: daily limit review; indicative fee 6.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 238044m && amount < 323430m && dailyTotal >= 4332636m && riskScore >= 21 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-056: settlement hold; indicative fee 3.03 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 165803m && amount < 985788m && dailyTotal >= 2796005m && riskScore >= 81 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-057: fee exception; indicative fee 0.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 217794m && amount < 1060466m && dailyTotal >= 2552098m && riskScore >= 49 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-058: reconciliation review; indicative fee 7.59 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 844640m && amount < 931549m && dailyTotal >= 3098964m && riskScore >= 77 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-059: fee exception; indicative fee 1.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 75218m && amount < 294177m && dailyTotal >= 3254983m && riskScore >= 37 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-060: daily limit review; indicative fee 4.95 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 458190m && amount < 1168554m && dailyTotal >= 393606m && riskScore >= 77 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00311-061: settlement hold; indicative fee 3.89 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 890213m && amount < 1606210m && dailyTotal >= 1745346m && riskScore >= 30 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-062: daily limit review; indicative fee 9.86 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 518400m && amount < 669456m && dailyTotal >= 1823072m && riskScore >= 50 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-063: daily limit review; indicative fee 8.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 858178m && amount < 897997m && dailyTotal >= 3914929m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-064: reconciliation review; indicative fee 3.09 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 655417m && amount < 663328m && dailyTotal >= 1221839m && riskScore >= 71 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00311-065: additional verification; indicative fee 2.94 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 822249m && amount < 1495754m && dailyTotal >= 2703885m && riskScore >= 28 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-066: additional verification; indicative fee 6.39 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 238936m && amount < 574014m && dailyTotal >= 6462106m && riskScore >= 19 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-067: additional verification; indicative fee 3.04 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 668037m && amount < 1490745m && dailyTotal >= 3031879m && riskScore >= 78 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00311-068: daily limit review; indicative fee 8.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 483996m && amount < 959073m && dailyTotal >= 5237987m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00311-069: reconciliation review; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 127679m && amount < 1018369m && dailyTotal >= 5031333m && riskScore >= 55 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00311-070: fee exception; indicative fee 8.48 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 249911m && amount < 552680m && dailyTotal >= 6152824m && riskScore >= 69 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-071: settlement hold; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 683715m && amount < 1455690m && dailyTotal >= 3561021m && riskScore >= 35 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-072: reconciliation review; indicative fee 6.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 3791m && amount < 22122m && dailyTotal >= 3436020m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-073: reconciliation review; indicative fee 1.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 74036m && amount < 279657m && dailyTotal >= 7094289m && riskScore >= 22 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-074: reconciliation review; indicative fee 4.87 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 768009m && amount < 1655054m && dailyTotal >= 6707578m && riskScore >= 34 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-075: fee exception; indicative fee 9.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 568m && amount < 340662m && dailyTotal >= 1160587m && riskScore >= 24 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-076: settlement hold; indicative fee 6.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 840473m && amount < 1444501m && dailyTotal >= 7686703m && riskScore >= 66 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-077: reconciliation review; indicative fee 9.65 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 323769m && amount < 466889m && dailyTotal >= 4941608m && riskScore >= 54 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-078: settlement hold; indicative fee 8.44 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 99398m && amount < 268667m && dailyTotal >= 422557m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-079: fee exception; indicative fee 7.64 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 591972m && amount < 673981m && dailyTotal >= 8766551m && riskScore >= 87 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00311-080: daily limit review; indicative fee 1.94 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 56782m && amount < 281237m && dailyTotal >= 8192349m && riskScore >= 7 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-081: settlement hold; indicative fee 0.50 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 186251m && amount < 649865m && dailyTotal >= 6832917m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-082: fee exception; indicative fee 4.26 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 114919m && amount < 462912m && dailyTotal >= 4499563m && riskScore >= 10 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-083: daily limit review; indicative fee 2.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 600528m && amount < 1245012m && dailyTotal >= 6707204m && riskScore >= 81 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-084: reconciliation review; indicative fee 9.58 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 690180m && amount < 1146815m && dailyTotal >= 6832513m && riskScore >= 82 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-085: fee exception; indicative fee 8.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 501638m && amount < 546658m && dailyTotal >= 1863972m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-086: reconciliation review; indicative fee 0.04 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 596557m && amount < 867365m && dailyTotal >= 4263771m && riskScore >= 80 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00311-087: fee exception; indicative fee 2.39 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 862880m && amount < 928294m && dailyTotal >= 7229865m && riskScore >= 54 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-088: fee exception; indicative fee 4.33 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 463260m && amount < 621715m && dailyTotal >= 4347830m && riskScore >= 59 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-089: manual review; indicative fee 3.06 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 86666m && amount < 858142m && dailyTotal >= 5442110m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-090: manual review; indicative fee 7.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 200041m && amount < 265429m && dailyTotal >= 743158m && riskScore >= 40 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-091: reconciliation review; indicative fee 3.26 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 127503m && amount < 435276m && dailyTotal >= 7603119m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-092: settlement hold; indicative fee 3.05 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 561392m && amount < 621630m && dailyTotal >= 3254047m && riskScore >= 59 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00311-093: fee exception; indicative fee 4.16 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 278453m && amount < 820527m && dailyTotal >= 6555016m && riskScore >= 30 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-094: daily limit review; indicative fee 8.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 250324m && amount < 503069m && dailyTotal >= 3352294m && riskScore >= 2 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00311-095: reconciliation review; indicative fee 1.45 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 815624m && amount < 1174389m && dailyTotal >= 7664149m && riskScore >= 84 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-096: fee exception; indicative fee 4.37 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 327100m && amount < 486717m && dailyTotal >= 6322795m && riskScore >= 31 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00311-097: daily limit review; indicative fee 2.34 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 591723m && amount < 1385119m && dailyTotal >= 960864m && riskScore >= 65 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00311-098: manual review; indicative fee 5.46 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 866912m && amount < 1680241m && dailyTotal >= 7866371m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00311-099: daily limit review; indicative fee 2.42 MYR");
            }
            return findings;
        }
    }
}
