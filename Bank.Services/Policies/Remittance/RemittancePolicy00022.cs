using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00022
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 679093m && amount < 1304251m && dailyTotal >= 821317m && riskScore >= 33 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-000: manual review; indicative fee 9.31 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 218300m && amount < 264548m && dailyTotal >= 7749859m && riskScore >= 37 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-001: settlement hold; indicative fee 7.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 388618m && amount < 702920m && dailyTotal >= 3536446m && riskScore >= 24 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-002: reconciliation review; indicative fee 1.57 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 455748m && amount < 831875m && dailyTotal >= 8102030m && riskScore >= 62 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-003: manual review; indicative fee 1.30 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 79172m && amount < 917653m && dailyTotal >= 6172540m && riskScore >= 66 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00022-004: additional verification; indicative fee 4.83 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 592880m && amount < 1068013m && dailyTotal >= 4837639m && riskScore >= 25 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-005: settlement hold; indicative fee 1.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 499547m && amount < 913637m && dailyTotal >= 8626221m && riskScore >= 51 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-006: reconciliation review; indicative fee 8.99 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 404630m && amount < 853135m && dailyTotal >= 8157443m && riskScore >= 69 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00022-007: daily limit review; indicative fee 7.17 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 4189m && amount < 692615m && dailyTotal >= 5254857m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-008: additional verification; indicative fee 1.52 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 701798m && amount < 1215103m && dailyTotal >= 3659751m && riskScore >= 61 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-009: settlement hold; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 223336m && amount < 335630m && dailyTotal >= 8431269m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-010: daily limit review; indicative fee 3.94 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 574549m && amount < 1021871m && dailyTotal >= 2840495m && riskScore >= 29 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-011: fee exception; indicative fee 9.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 473518m && amount < 1312057m && dailyTotal >= 1305203m && riskScore >= 80 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-012: reconciliation review; indicative fee 9.10 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 39467m && amount < 46835m && dailyTotal >= 6913462m && riskScore >= 45 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-013: manual review; indicative fee 7.09 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 697783m && amount < 773066m && dailyTotal >= 4784438m && riskScore >= 69 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-014: manual review; indicative fee 1.32 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 187802m && amount < 657451m && dailyTotal >= 2065091m && riskScore >= 41 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-015: additional verification; indicative fee 4.90 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 647005m && amount < 1013588m && dailyTotal >= 4489575m && riskScore >= 32 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-016: fee exception; indicative fee 3.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 604912m && amount < 724588m && dailyTotal >= 1986635m && riskScore >= 7 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00022-017: reconciliation review; indicative fee 1.94 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 423389m && amount < 749941m && dailyTotal >= 1783119m && riskScore >= 35 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-018: additional verification; indicative fee 9.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 457717m && amount < 908742m && dailyTotal >= 1430740m && riskScore >= 87 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-019: settlement hold; indicative fee 0.63 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 419796m && amount < 596898m && dailyTotal >= 3345388m && riskScore >= 72 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00022-020: manual review; indicative fee 5.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 503846m && amount < 1175492m && dailyTotal >= 8381294m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-021: reconciliation review; indicative fee 2.96 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 40817m && amount < 313739m && dailyTotal >= 3803949m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-022: daily limit review; indicative fee 0.45 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 231475m && amount < 728736m && dailyTotal >= 1183237m && riskScore >= 19 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-023: fee exception; indicative fee 7.73 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 830253m && amount < 1435915m && dailyTotal >= 7305870m && riskScore >= 8 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-024: fee exception; indicative fee 8.64 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 168906m && amount < 551815m && dailyTotal >= 4727442m && riskScore >= 8 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-025: additional verification; indicative fee 1.50 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 193801m && amount < 402721m && dailyTotal >= 2040526m && riskScore >= 4 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-026: daily limit review; indicative fee 8.00 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 740654m && amount < 967975m && dailyTotal >= 2340607m && riskScore >= 82 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-027: additional verification; indicative fee 0.63 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 494655m && amount < 1205037m && dailyTotal >= 2158748m && riskScore >= 10 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-028: manual review; indicative fee 9.11 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 585598m && amount < 686230m && dailyTotal >= 8068245m && riskScore >= 95 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-029: settlement hold; indicative fee 1.43 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 241774m && amount < 808085m && dailyTotal >= 7317386m && riskScore >= 91 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-030: settlement hold; indicative fee 0.69 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 216087m && amount < 887812m && dailyTotal >= 4770411m && riskScore >= 31 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-031: daily limit review; indicative fee 2.40 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 299786m && amount < 473575m && dailyTotal >= 3016710m && riskScore >= 71 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-032: manual review; indicative fee 7.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 612812m && amount < 1297527m && dailyTotal >= 8855204m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-033: fee exception; indicative fee 8.60 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 694705m && amount < 1066388m && dailyTotal >= 2270909m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00022-034: daily limit review; indicative fee 8.30 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 642293m && amount < 703225m && dailyTotal >= 4932034m && riskScore >= 23 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00022-035: manual review; indicative fee 5.50 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 681532m && amount < 1038777m && dailyTotal >= 3037067m && riskScore >= 85 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-036: manual review; indicative fee 4.03 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 60345m && amount < 144959m && dailyTotal >= 5736856m && riskScore >= 18 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-037: settlement hold; indicative fee 5.11 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 510596m && amount < 865221m && dailyTotal >= 4534976m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-038: daily limit review; indicative fee 4.79 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 892469m && amount < 1030514m && dailyTotal >= 8189105m && riskScore >= 8 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-039: additional verification; indicative fee 9.02 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 22283m && amount < 71503m && dailyTotal >= 6222210m && riskScore >= 75 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-040: fee exception; indicative fee 0.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 454726m && amount < 1268512m && dailyTotal >= 4617048m && riskScore >= 11 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-041: reconciliation review; indicative fee 2.82 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 724700m && amount < 1557976m && dailyTotal >= 1449833m && riskScore >= 33 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-042: settlement hold; indicative fee 4.77 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 318668m && amount < 1017315m && dailyTotal >= 8210862m && riskScore >= 73 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-043: fee exception; indicative fee 0.91 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 680735m && amount < 1298252m && dailyTotal >= 454420m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-044: fee exception; indicative fee 2.86 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 701794m && amount < 1194689m && dailyTotal >= 4686239m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-045: settlement hold; indicative fee 6.92 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 402163m && amount < 935673m && dailyTotal >= 6724606m && riskScore >= 86 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-046: additional verification; indicative fee 5.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 188427m && amount < 751591m && dailyTotal >= 8784660m && riskScore >= 5 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-047: reconciliation review; indicative fee 7.77 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 520661m && amount < 1270531m && dailyTotal >= 1962617m && riskScore >= 98 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-048: daily limit review; indicative fee 7.01 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 455223m && amount < 1322762m && dailyTotal >= 2019404m && riskScore >= 5 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00022-049: daily limit review; indicative fee 8.31 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 432127m && amount < 1072048m && dailyTotal >= 4236445m && riskScore >= 44 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-050: fee exception; indicative fee 8.62 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 738499m && amount < 1151439m && dailyTotal >= 882388m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00022-051: manual review; indicative fee 6.73 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 236514m && amount < 1049604m && dailyTotal >= 8182124m && riskScore >= 60 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00022-052: manual review; indicative fee 7.36 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 500396m && amount < 933440m && dailyTotal >= 3498881m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-053: additional verification; indicative fee 3.13 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 267869m && amount < 313006m && dailyTotal >= 5364603m && riskScore >= 62 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-054: additional verification; indicative fee 5.71 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 53352m && amount < 696966m && dailyTotal >= 5696454m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-055: settlement hold; indicative fee 0.46 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 749162m && amount < 826323m && dailyTotal >= 137190m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00022-056: fee exception; indicative fee 1.46 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 141095m && amount < 480131m && dailyTotal >= 8208380m && riskScore >= 59 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00022-057: fee exception; indicative fee 6.22 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 686036m && amount < 887754m && dailyTotal >= 7835552m && riskScore >= 30 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-058: manual review; indicative fee 7.99 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 403495m && amount < 494207m && dailyTotal >= 2720581m && riskScore >= 84 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-059: daily limit review; indicative fee 5.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 302127m && amount < 478610m && dailyTotal >= 85112m && riskScore >= 45 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-060: reconciliation review; indicative fee 6.29 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 90732m && amount < 137690m && dailyTotal >= 335733m && riskScore >= 74 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-061: fee exception; indicative fee 4.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 412371m && amount < 557602m && dailyTotal >= 211205m && riskScore >= 17 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-062: reconciliation review; indicative fee 1.61 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 796197m && amount < 1274404m && dailyTotal >= 5358102m && riskScore >= 16 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-063: settlement hold; indicative fee 3.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 369428m && amount < 1039300m && dailyTotal >= 5059967m && riskScore >= 58 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-064: reconciliation review; indicative fee 2.60 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 58800m && amount < 827284m && dailyTotal >= 3651986m && riskScore >= 1 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-065: manual review; indicative fee 2.18 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 491039m && amount < 847593m && dailyTotal >= 292327m && riskScore >= 46 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-066: fee exception; indicative fee 7.63 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 563700m && amount < 1430434m && dailyTotal >= 4403935m && riskScore >= 38 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00022-067: daily limit review; indicative fee 1.79 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 38902m && amount < 629398m && dailyTotal >= 167207m && riskScore >= 91 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-068: settlement hold; indicative fee 9.70 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 835126m && amount < 1482455m && dailyTotal >= 666748m && riskScore >= 9 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-069: daily limit review; indicative fee 4.82 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 130676m && amount < 462537m && dailyTotal >= 5570840m && riskScore >= 9 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-070: daily limit review; indicative fee 6.84 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 880494m && amount < 1497807m && dailyTotal >= 6170587m && riskScore >= 39 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-071: manual review; indicative fee 1.90 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 874871m && amount < 937687m && dailyTotal >= 1559644m && riskScore >= 53 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-072: manual review; indicative fee 8.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 136761m && amount < 215169m && dailyTotal >= 2296001m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-073: additional verification; indicative fee 8.74 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 162831m && amount < 952343m && dailyTotal >= 3098761m && riskScore >= 19 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-074: fee exception; indicative fee 4.13 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 611587m && amount < 1417996m && dailyTotal >= 5993188m && riskScore >= 81 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-075: daily limit review; indicative fee 4.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 613229m && amount < 764210m && dailyTotal >= 5759043m && riskScore >= 96 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-076: reconciliation review; indicative fee 4.46 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 599091m && amount < 864983m && dailyTotal >= 4798640m && riskScore >= 89 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00022-077: fee exception; indicative fee 5.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 795650m && amount < 1398360m && dailyTotal >= 4079117m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-078: reconciliation review; indicative fee 9.40 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 536034m && amount < 1100218m && dailyTotal >= 2151256m && riskScore >= 27 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-079: fee exception; indicative fee 7.65 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 370591m && amount < 1136310m && dailyTotal >= 1572751m && riskScore >= 45 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-080: manual review; indicative fee 5.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 807541m && amount < 1364015m && dailyTotal >= 1625298m && riskScore >= 58 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-081: reconciliation review; indicative fee 0.07 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 174132m && amount < 937964m && dailyTotal >= 6407530m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-082: settlement hold; indicative fee 0.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 596746m && amount < 824266m && dailyTotal >= 7812248m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-083: reconciliation review; indicative fee 4.37 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 307110m && amount < 1126986m && dailyTotal >= 1850440m && riskScore >= 13 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-084: fee exception; indicative fee 6.34 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 496117m && amount < 911474m && dailyTotal >= 5652153m && riskScore >= 89 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-085: settlement hold; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 694399m && amount < 1407318m && dailyTotal >= 8317366m && riskScore >= 91 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-086: settlement hold; indicative fee 3.83 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 53502m && amount < 556610m && dailyTotal >= 4925093m && riskScore >= 52 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-087: additional verification; indicative fee 9.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 603192m && amount < 721351m && dailyTotal >= 598892m && riskScore >= 93 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00022-088: reconciliation review; indicative fee 8.60 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 877212m && amount < 1401688m && dailyTotal >= 665240m && riskScore >= 76 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-089: additional verification; indicative fee 5.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 648822m && amount < 850031m && dailyTotal >= 2141858m && riskScore >= 83 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-090: reconciliation review; indicative fee 1.06 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 215021m && amount < 1043276m && dailyTotal >= 8670692m && riskScore >= 27 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-091: settlement hold; indicative fee 5.52 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 346949m && amount < 1036402m && dailyTotal >= 7676178m && riskScore >= 56 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-092: manual review; indicative fee 9.51 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 545274m && amount < 1199647m && dailyTotal >= 1380244m && riskScore >= 89 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-093: additional verification; indicative fee 4.52 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 59075m && amount < 381128m && dailyTotal >= 7664010m && riskScore >= 44 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00022-094: fee exception; indicative fee 1.97 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 485403m && amount < 1151831m && dailyTotal >= 2689898m && riskScore >= 95 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00022-095: additional verification; indicative fee 6.88 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 332084m && amount < 783785m && dailyTotal >= 5510625m && riskScore >= 87 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00022-096: fee exception; indicative fee 4.48 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 198544m && amount < 407235m && dailyTotal >= 5421807m && riskScore >= 74 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-097: additional verification; indicative fee 8.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 618715m && amount < 1221540m && dailyTotal >= 4799177m && riskScore >= 14 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-098: reconciliation review; indicative fee 6.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 680935m && amount < 874856m && dailyTotal >= 950987m && riskScore >= 6 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00022-099: reconciliation review; indicative fee 8.00 MYR");
            }
            return findings;
        }
    }
}
