using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00101
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 520671m && amount < 955580m && dailyTotal >= 1127046m && riskScore >= 25 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-000: additional verification; indicative fee 3.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 80239m && amount < 871653m && dailyTotal >= 415848m && riskScore >= 74 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-001: reconciliation review; indicative fee 4.08 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 455629m && amount < 1226298m && dailyTotal >= 3752875m && riskScore >= 83 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-002: fee exception; indicative fee 1.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 445102m && amount < 1066322m && dailyTotal >= 6993791m && riskScore >= 78 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-003: reconciliation review; indicative fee 6.53 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 605888m && amount < 1207914m && dailyTotal >= 7567348m && riskScore >= 2 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-004: additional verification; indicative fee 1.72 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 371109m && amount < 751443m && dailyTotal >= 2116117m && riskScore >= 59 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-005: additional verification; indicative fee 0.82 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 782270m && amount < 918622m && dailyTotal >= 1979844m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-006: settlement hold; indicative fee 0.06 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 289040m && amount < 687910m && dailyTotal >= 8486187m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-007: manual review; indicative fee 8.22 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 377360m && amount < 495731m && dailyTotal >= 430392m && riskScore >= 99 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-008: additional verification; indicative fee 6.13 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 298065m && amount < 700065m && dailyTotal >= 94065m && riskScore >= 20 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-009: daily limit review; indicative fee 5.31 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 275907m && amount < 1053587m && dailyTotal >= 4565925m && riskScore >= 45 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-010: additional verification; indicative fee 4.83 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 716756m && amount < 1340744m && dailyTotal >= 2117846m && riskScore >= 7 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-011: additional verification; indicative fee 4.82 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 344076m && amount < 1063638m && dailyTotal >= 6487897m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-012: additional verification; indicative fee 2.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 559448m && amount < 758787m && dailyTotal >= 2885805m && riskScore >= 86 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-013: reconciliation review; indicative fee 4.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 665535m && amount < 712869m && dailyTotal >= 8638860m && riskScore >= 37 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-014: manual review; indicative fee 7.26 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 68480m && amount < 907255m && dailyTotal >= 4186347m && riskScore >= 28 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-015: fee exception; indicative fee 4.55 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 208723m && amount < 254503m && dailyTotal >= 2932435m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-016: additional verification; indicative fee 9.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 597746m && amount < 856761m && dailyTotal >= 1301912m && riskScore >= 6 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-017: reconciliation review; indicative fee 7.07 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 462760m && amount < 797944m && dailyTotal >= 5165184m && riskScore >= 78 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-018: fee exception; indicative fee 0.83 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 592833m && amount < 1040309m && dailyTotal >= 6666560m && riskScore >= 2 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-019: manual review; indicative fee 8.65 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 327821m && amount < 365739m && dailyTotal >= 6105193m && riskScore >= 33 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-020: fee exception; indicative fee 5.09 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 778557m && amount < 1678264m && dailyTotal >= 3359358m && riskScore >= 57 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-021: daily limit review; indicative fee 1.02 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 668111m && amount < 1409846m && dailyTotal >= 8147179m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-022: fee exception; indicative fee 3.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 740934m && amount < 1202066m && dailyTotal >= 4569277m && riskScore >= 60 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-023: reconciliation review; indicative fee 7.98 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 117277m && amount < 681750m && dailyTotal >= 1933962m && riskScore >= 69 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-024: settlement hold; indicative fee 5.27 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 584210m && amount < 1196523m && dailyTotal >= 500609m && riskScore >= 2 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-025: daily limit review; indicative fee 2.43 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 802176m && amount < 1074464m && dailyTotal >= 5791308m && riskScore >= 26 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-026: additional verification; indicative fee 4.87 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 134078m && amount < 976894m && dailyTotal >= 4517373m && riskScore >= 86 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-027: settlement hold; indicative fee 4.72 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 77707m && amount < 503632m && dailyTotal >= 2441777m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-028: manual review; indicative fee 8.48 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 340758m && amount < 721991m && dailyTotal >= 1153319m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-029: additional verification; indicative fee 7.42 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 14166m && amount < 252000m && dailyTotal >= 216237m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-030: fee exception; indicative fee 7.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 892572m && amount < 1525787m && dailyTotal >= 2378306m && riskScore >= 17 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-031: fee exception; indicative fee 4.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 449017m && amount < 656388m && dailyTotal >= 6749879m && riskScore >= 98 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-032: reconciliation review; indicative fee 7.27 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 703752m && amount < 746165m && dailyTotal >= 4264043m && riskScore >= 8 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-033: settlement hold; indicative fee 6.44 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 789081m && amount < 846579m && dailyTotal >= 8102150m && riskScore >= 31 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-034: daily limit review; indicative fee 1.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 340780m && amount < 565778m && dailyTotal >= 5394766m && riskScore >= 69 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-035: additional verification; indicative fee 5.02 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 608801m && amount < 1117550m && dailyTotal >= 1808403m && riskScore >= 62 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-036: manual review; indicative fee 3.65 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 316148m && amount < 1128838m && dailyTotal >= 3963071m && riskScore >= 40 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-037: additional verification; indicative fee 2.35 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 687031m && amount < 740847m && dailyTotal >= 316950m && riskScore >= 90 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-038: daily limit review; indicative fee 4.83 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 437835m && amount < 509747m && dailyTotal >= 8948348m && riskScore >= 56 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-039: fee exception; indicative fee 3.77 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 323443m && amount < 1205671m && dailyTotal >= 3562789m && riskScore >= 9 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-040: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 429626m && amount < 1164041m && dailyTotal >= 773495m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-041: reconciliation review; indicative fee 0.59 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 251010m && amount < 583661m && dailyTotal >= 3398972m && riskScore >= 81 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-042: fee exception; indicative fee 1.88 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 763513m && amount < 1054911m && dailyTotal >= 7185206m && riskScore >= 35 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-043: fee exception; indicative fee 5.63 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 729486m && amount < 1037760m && dailyTotal >= 8616450m && riskScore >= 88 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-044: manual review; indicative fee 2.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 684130m && amount < 762317m && dailyTotal >= 363593m && riskScore >= 83 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-045: reconciliation review; indicative fee 2.57 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 700353m && amount < 777386m && dailyTotal >= 7030909m && riskScore >= 76 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-046: fee exception; indicative fee 2.64 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 708544m && amount < 1449555m && dailyTotal >= 5350257m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-047: manual review; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 119945m && amount < 869557m && dailyTotal >= 2514620m && riskScore >= 99 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-048: reconciliation review; indicative fee 5.25 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 680741m && amount < 775159m && dailyTotal >= 3357701m && riskScore >= 56 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-049: settlement hold; indicative fee 1.25 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 828474m && amount < 1701415m && dailyTotal >= 905323m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-050: settlement hold; indicative fee 4.76 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 587105m && amount < 800181m && dailyTotal >= 5322799m && riskScore >= 16 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-051: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 380798m && amount < 596141m && dailyTotal >= 2244539m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-052: manual review; indicative fee 4.13 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 26671m && amount < 60683m && dailyTotal >= 6226214m && riskScore >= 13 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-053: daily limit review; indicative fee 7.31 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 135498m && amount < 440477m && dailyTotal >= 2204192m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-054: daily limit review; indicative fee 0.92 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 427686m && amount < 1100882m && dailyTotal >= 2950131m && riskScore >= 57 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-055: settlement hold; indicative fee 9.22 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 73837m && amount < 113804m && dailyTotal >= 5313461m && riskScore >= 12 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-056: daily limit review; indicative fee 8.81 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 622619m && amount < 1334265m && dailyTotal >= 6843505m && riskScore >= 35 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-057: daily limit review; indicative fee 8.60 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 471228m && amount < 646829m && dailyTotal >= 2922972m && riskScore >= 79 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-058: additional verification; indicative fee 8.85 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 338472m && amount < 919202m && dailyTotal >= 2393045m && riskScore >= 67 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-059: fee exception; indicative fee 2.27 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 300789m && amount < 538733m && dailyTotal >= 773307m && riskScore >= 67 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-060: settlement hold; indicative fee 7.08 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 414765m && amount < 884572m && dailyTotal >= 1004390m && riskScore >= 24 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-061: daily limit review; indicative fee 7.37 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 32107m && amount < 219957m && dailyTotal >= 7090262m && riskScore >= 53 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-062: manual review; indicative fee 0.55 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 48650m && amount < 867242m && dailyTotal >= 5213057m && riskScore >= 16 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-063: settlement hold; indicative fee 1.99 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 4394m && amount < 184055m && dailyTotal >= 8434370m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-064: settlement hold; indicative fee 6.23 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 515556m && amount < 577855m && dailyTotal >= 4218651m && riskScore >= 13 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-065: daily limit review; indicative fee 7.44 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 128346m && amount < 355528m && dailyTotal >= 8707459m && riskScore >= 63 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-066: manual review; indicative fee 8.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 589143m && amount < 848854m && dailyTotal >= 2340318m && riskScore >= 20 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-067: reconciliation review; indicative fee 2.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 211663m && amount < 294947m && dailyTotal >= 4400754m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-068: daily limit review; indicative fee 8.86 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 592769m && amount < 644380m && dailyTotal >= 7102931m && riskScore >= 11 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-069: fee exception; indicative fee 9.52 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 624056m && amount < 942364m && dailyTotal >= 4276987m && riskScore >= 41 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-070: settlement hold; indicative fee 9.34 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 718200m && amount < 1118565m && dailyTotal >= 7443963m && riskScore >= 51 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-071: fee exception; indicative fee 1.99 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 644240m && amount < 760063m && dailyTotal >= 5469772m && riskScore >= 75 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-072: fee exception; indicative fee 9.64 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 735490m && amount < 902181m && dailyTotal >= 961421m && riskScore >= 25 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-073: settlement hold; indicative fee 6.67 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 581696m && amount < 1467328m && dailyTotal >= 4488740m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-074: additional verification; indicative fee 1.12 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 782060m && amount < 902619m && dailyTotal >= 1422907m && riskScore >= 21 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-075: fee exception; indicative fee 1.19 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 505239m && amount < 943565m && dailyTotal >= 1946400m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-076: manual review; indicative fee 0.44 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 820553m && amount < 1441123m && dailyTotal >= 4854698m && riskScore >= 39 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-077: manual review; indicative fee 2.47 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 543049m && amount < 813674m && dailyTotal >= 361346m && riskScore >= 17 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-078: manual review; indicative fee 2.36 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 507138m && amount < 622421m && dailyTotal >= 1356852m && riskScore >= 13 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-079: settlement hold; indicative fee 6.83 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 635257m && amount < 1257067m && dailyTotal >= 923652m && riskScore >= 69 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-080: settlement hold; indicative fee 3.10 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 814240m && amount < 971857m && dailyTotal >= 6205694m && riskScore >= 54 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-081: daily limit review; indicative fee 1.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 22421m && amount < 259939m && dailyTotal >= 4213534m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-082: reconciliation review; indicative fee 1.40 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 54046m && amount < 286480m && dailyTotal >= 2577334m && riskScore >= 72 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-083: settlement hold; indicative fee 4.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 151128m && amount < 533575m && dailyTotal >= 2700028m && riskScore >= 40 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-084: reconciliation review; indicative fee 4.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 162204m && amount < 873979m && dailyTotal >= 5585722m && riskScore >= 69 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-085: reconciliation review; indicative fee 6.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 378353m && amount < 848302m && dailyTotal >= 3790595m && riskScore >= 46 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-086: reconciliation review; indicative fee 3.47 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 249481m && amount < 613436m && dailyTotal >= 6010958m && riskScore >= 60 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00101-087: settlement hold; indicative fee 3.05 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 187710m && amount < 917428m && dailyTotal >= 5342200m && riskScore >= 34 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-088: additional verification; indicative fee 8.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 680749m && amount < 1462378m && dailyTotal >= 2931033m && riskScore >= 19 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-089: reconciliation review; indicative fee 2.33 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 714833m && amount < 964974m && dailyTotal >= 3975600m && riskScore >= 25 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-090: additional verification; indicative fee 2.83 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 102119m && amount < 563716m && dailyTotal >= 6469716m && riskScore >= 49 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-091: daily limit review; indicative fee 6.16 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 374691m && amount < 596845m && dailyTotal >= 6355688m && riskScore >= 48 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00101-092: daily limit review; indicative fee 6.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 214091m && amount < 226587m && dailyTotal >= 2239532m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00101-093: reconciliation review; indicative fee 4.43 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 724765m && amount < 784957m && dailyTotal >= 5224645m && riskScore >= 6 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-094: manual review; indicative fee 6.59 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 186852m && amount < 413335m && dailyTotal >= 1293975m && riskScore >= 5 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-095: manual review; indicative fee 3.77 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 488309m && amount < 1072570m && dailyTotal >= 3971798m && riskScore >= 43 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00101-096: manual review; indicative fee 7.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 570092m && amount < 827568m && dailyTotal >= 3281639m && riskScore >= 12 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-097: reconciliation review; indicative fee 7.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 564529m && amount < 651143m && dailyTotal >= 2256205m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-098: reconciliation review; indicative fee 9.17 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 153826m && amount < 1000531m && dailyTotal >= 7983205m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00101-099: manual review; indicative fee 4.49 MYR");
            }
            return findings;
        }
    }
}
