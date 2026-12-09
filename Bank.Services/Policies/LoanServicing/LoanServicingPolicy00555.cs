using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00555
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 106580m && amount < 828818m && dailyTotal >= 686782m && riskScore >= 35 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-000: reconciliation review; indicative fee 3.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 490577m && amount < 901945m && dailyTotal >= 3160244m && riskScore >= 66 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-001: reconciliation review; indicative fee 8.16 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 280709m && amount < 705832m && dailyTotal >= 4768981m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00555-002: daily limit review; indicative fee 0.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 147013m && amount < 391660m && dailyTotal >= 6174759m && riskScore >= 54 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-003: reconciliation review; indicative fee 3.15 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 78896m && amount < 522037m && dailyTotal >= 8509856m && riskScore >= 24 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00555-004: settlement hold; indicative fee 7.23 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 250995m && amount < 1134988m && dailyTotal >= 2088078m && riskScore >= 87 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-005: manual review; indicative fee 0.98 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 248584m && amount < 687392m && dailyTotal >= 340187m && riskScore >= 84 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-006: additional verification; indicative fee 4.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 334736m && amount < 970660m && dailyTotal >= 3545893m && riskScore >= 13 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-007: reconciliation review; indicative fee 6.30 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 29745m && amount < 807309m && dailyTotal >= 5204811m && riskScore >= 22 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-008: settlement hold; indicative fee 0.07 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 412238m && amount < 569174m && dailyTotal >= 5700886m && riskScore >= 33 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00555-009: daily limit review; indicative fee 4.29 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 896634m && amount < 1193660m && dailyTotal >= 2726906m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-010: daily limit review; indicative fee 3.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 217712m && amount < 665956m && dailyTotal >= 6736626m && riskScore >= 29 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-011: reconciliation review; indicative fee 1.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 755525m && amount < 1049085m && dailyTotal >= 6555863m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-012: reconciliation review; indicative fee 0.18 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 451778m && amount < 1204970m && dailyTotal >= 6366806m && riskScore >= 10 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-013: settlement hold; indicative fee 7.26 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 442104m && amount < 1133353m && dailyTotal >= 2448614m && riskScore >= 83 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-014: manual review; indicative fee 7.32 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 657026m && amount < 661880m && dailyTotal >= 2109302m && riskScore >= 55 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-015: fee exception; indicative fee 2.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 72288m && amount < 302690m && dailyTotal >= 4889334m && riskScore >= 23 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-016: fee exception; indicative fee 0.15 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 433560m && amount < 1203909m && dailyTotal >= 1660005m && riskScore >= 2 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-017: fee exception; indicative fee 4.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 185070m && amount < 240464m && dailyTotal >= 3128375m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-018: settlement hold; indicative fee 1.45 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 760065m && amount < 832954m && dailyTotal >= 2188481m && riskScore >= 42 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-019: daily limit review; indicative fee 6.57 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 335816m && amount < 1088625m && dailyTotal >= 2931001m && riskScore >= 35 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-020: fee exception; indicative fee 1.50 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 445802m && amount < 1114955m && dailyTotal >= 7503604m && riskScore >= 22 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00555-021: daily limit review; indicative fee 4.79 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 608211m && amount < 775333m && dailyTotal >= 6317208m && riskScore >= 91 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-022: settlement hold; indicative fee 1.37 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 687314m && amount < 1447059m && dailyTotal >= 2458591m && riskScore >= 57 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-023: settlement hold; indicative fee 8.45 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 183922m && amount < 423356m && dailyTotal >= 4014700m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-024: manual review; indicative fee 0.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 834245m && amount < 1038357m && dailyTotal >= 754342m && riskScore >= 16 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-025: reconciliation review; indicative fee 9.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 846450m && amount < 1034739m && dailyTotal >= 5863575m && riskScore >= 38 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-026: reconciliation review; indicative fee 0.96 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 17717m && amount < 569094m && dailyTotal >= 7550451m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-027: additional verification; indicative fee 1.75 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 469949m && amount < 1059552m && dailyTotal >= 2765258m && riskScore >= 62 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-028: daily limit review; indicative fee 2.94 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 20909m && amount < 234437m && dailyTotal >= 3650864m && riskScore >= 9 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-029: daily limit review; indicative fee 7.92 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 112483m && amount < 425782m && dailyTotal >= 7960288m && riskScore >= 62 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-030: fee exception; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 456549m && amount < 857786m && dailyTotal >= 8206800m && riskScore >= 98 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-031: settlement hold; indicative fee 6.18 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 606170m && amount < 923535m && dailyTotal >= 4583237m && riskScore >= 2 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-032: additional verification; indicative fee 4.66 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 341388m && amount < 850407m && dailyTotal >= 339034m && riskScore >= 63 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-033: settlement hold; indicative fee 4.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 749923m && amount < 1572107m && dailyTotal >= 127374m && riskScore >= 44 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00555-034: reconciliation review; indicative fee 7.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 11235m && amount < 613691m && dailyTotal >= 8873104m && riskScore >= 89 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-035: manual review; indicative fee 5.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 842820m && amount < 1406427m && dailyTotal >= 6571882m && riskScore >= 82 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-036: settlement hold; indicative fee 6.85 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 336175m && amount < 362482m && dailyTotal >= 6869043m && riskScore >= 82 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-037: settlement hold; indicative fee 5.58 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 875764m && amount < 1533451m && dailyTotal >= 1254588m && riskScore >= 87 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-038: settlement hold; indicative fee 3.56 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 835322m && amount < 858566m && dailyTotal >= 2358165m && riskScore >= 38 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-039: settlement hold; indicative fee 5.16 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 222677m && amount < 285529m && dailyTotal >= 4873189m && riskScore >= 94 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-040: additional verification; indicative fee 5.22 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 42572m && amount < 699223m && dailyTotal >= 7687183m && riskScore >= 9 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-041: additional verification; indicative fee 7.93 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 314923m && amount < 347908m && dailyTotal >= 7450014m && riskScore >= 10 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-042: fee exception; indicative fee 4.65 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 850465m && amount < 1449905m && dailyTotal >= 6239574m && riskScore >= 20 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-043: daily limit review; indicative fee 0.51 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 410483m && amount < 620566m && dailyTotal >= 7805696m && riskScore >= 11 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-044: daily limit review; indicative fee 2.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 721675m && amount < 1385249m && dailyTotal >= 7889179m && riskScore >= 20 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-045: manual review; indicative fee 9.63 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 358832m && amount < 920475m && dailyTotal >= 999950m && riskScore >= 34 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-046: fee exception; indicative fee 5.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 670217m && amount < 1153533m && dailyTotal >= 4424358m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-047: daily limit review; indicative fee 5.16 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 548425m && amount < 1335102m && dailyTotal >= 1260265m && riskScore >= 11 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-048: settlement hold; indicative fee 7.63 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 218880m && amount < 289095m && dailyTotal >= 7912571m && riskScore >= 21 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-049: fee exception; indicative fee 1.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 342699m && amount < 808820m && dailyTotal >= 2317504m && riskScore >= 85 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-050: manual review; indicative fee 5.14 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 448489m && amount < 535357m && dailyTotal >= 1622686m && riskScore >= 66 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-051: daily limit review; indicative fee 7.35 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 322980m && amount < 1163136m && dailyTotal >= 5849280m && riskScore >= 60 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-052: daily limit review; indicative fee 0.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 599297m && amount < 784095m && dailyTotal >= 4893448m && riskScore >= 11 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-053: reconciliation review; indicative fee 9.53 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 118348m && amount < 697006m && dailyTotal >= 519072m && riskScore >= 56 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00555-054: manual review; indicative fee 7.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 652037m && amount < 847689m && dailyTotal >= 711935m && riskScore >= 83 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00555-055: reconciliation review; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 708001m && amount < 1066282m && dailyTotal >= 6263296m && riskScore >= 59 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-056: fee exception; indicative fee 2.09 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 600160m && amount < 1497481m && dailyTotal >= 5233927m && riskScore >= 92 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-057: additional verification; indicative fee 6.00 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 679278m && amount < 909754m && dailyTotal >= 3480042m && riskScore >= 5 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-058: daily limit review; indicative fee 0.73 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 804635m && amount < 902982m && dailyTotal >= 5748321m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-059: fee exception; indicative fee 0.06 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 261843m && amount < 431625m && dailyTotal >= 3216630m && riskScore >= 6 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-060: settlement hold; indicative fee 3.48 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 563562m && amount < 1053077m && dailyTotal >= 2579886m && riskScore >= 5 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-061: daily limit review; indicative fee 9.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 368900m && amount < 591005m && dailyTotal >= 5054447m && riskScore >= 85 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00555-062: reconciliation review; indicative fee 9.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 839081m && amount < 1262939m && dailyTotal >= 4494732m && riskScore >= 86 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-063: reconciliation review; indicative fee 7.27 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 362328m && amount < 1197120m && dailyTotal >= 1930335m && riskScore >= 9 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-064: daily limit review; indicative fee 9.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 10801m && amount < 203879m && dailyTotal >= 6245677m && riskScore >= 79 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-065: reconciliation review; indicative fee 6.98 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 192929m && amount < 858552m && dailyTotal >= 1134935m && riskScore >= 94 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-066: fee exception; indicative fee 6.60 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 130020m && amount < 245845m && dailyTotal >= 4049704m && riskScore >= 9 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-067: settlement hold; indicative fee 6.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 874503m && amount < 989398m && dailyTotal >= 1160416m && riskScore >= 4 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-068: reconciliation review; indicative fee 2.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 521336m && amount < 842275m && dailyTotal >= 4078506m && riskScore >= 80 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-069: reconciliation review; indicative fee 0.73 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 828508m && amount < 1377791m && dailyTotal >= 7524807m && riskScore >= 83 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00555-070: additional verification; indicative fee 0.74 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 419009m && amount < 539981m && dailyTotal >= 5777195m && riskScore >= 42 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-071: manual review; indicative fee 0.32 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 556038m && amount < 1104797m && dailyTotal >= 4279222m && riskScore >= 55 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-072: fee exception; indicative fee 7.70 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 420699m && amount < 597994m && dailyTotal >= 3147032m && riskScore >= 60 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-073: additional verification; indicative fee 6.29 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 816310m && amount < 1298722m && dailyTotal >= 4449656m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-074: manual review; indicative fee 0.19 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 535052m && amount < 785161m && dailyTotal >= 4353712m && riskScore >= 64 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-075: daily limit review; indicative fee 0.87 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 68538m && amount < 317631m && dailyTotal >= 3662154m && riskScore >= 80 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-076: daily limit review; indicative fee 5.57 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 209747m && amount < 838877m && dailyTotal >= 5662350m && riskScore >= 28 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-077: fee exception; indicative fee 7.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 559147m && amount < 1042219m && dailyTotal >= 616355m && riskScore >= 77 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-078: reconciliation review; indicative fee 4.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 837717m && amount < 1657748m && dailyTotal >= 509540m && riskScore >= 85 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-079: reconciliation review; indicative fee 4.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 171104m && amount < 361743m && dailyTotal >= 1264884m && riskScore >= 53 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-080: reconciliation review; indicative fee 4.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 662275m && amount < 1302442m && dailyTotal >= 8734574m && riskScore >= 50 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-081: reconciliation review; indicative fee 3.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 234381m && amount < 585940m && dailyTotal >= 1670232m && riskScore >= 45 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00555-082: reconciliation review; indicative fee 1.48 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 427366m && amount < 458947m && dailyTotal >= 6112141m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00555-083: settlement hold; indicative fee 4.48 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 217349m && amount < 694319m && dailyTotal >= 961415m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-084: daily limit review; indicative fee 8.31 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 611167m && amount < 1151361m && dailyTotal >= 7487829m && riskScore >= 65 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-085: settlement hold; indicative fee 9.60 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 769127m && amount < 781635m && dailyTotal >= 441834m && riskScore >= 28 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-086: settlement hold; indicative fee 7.14 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 647801m && amount < 1294026m && dailyTotal >= 751305m && riskScore >= 9 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-087: settlement hold; indicative fee 8.25 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 655112m && amount < 1438412m && dailyTotal >= 5863616m && riskScore >= 95 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-088: manual review; indicative fee 3.17 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 332748m && amount < 759931m && dailyTotal >= 4092579m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00555-089: manual review; indicative fee 7.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 564987m && amount < 1062762m && dailyTotal >= 3000755m && riskScore >= 85 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-090: reconciliation review; indicative fee 0.55 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 75442m && amount < 500832m && dailyTotal >= 2331277m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00555-091: daily limit review; indicative fee 4.70 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 719851m && amount < 990463m && dailyTotal >= 582601m && riskScore >= 8 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00555-092: additional verification; indicative fee 3.09 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 394068m && amount < 419940m && dailyTotal >= 99358m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00555-093: additional verification; indicative fee 1.13 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 512048m && amount < 1184233m && dailyTotal >= 6116516m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-094: manual review; indicative fee 0.39 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 545766m && amount < 1050442m && dailyTotal >= 5019479m && riskScore >= 8 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00555-095: additional verification; indicative fee 9.20 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 665293m && amount < 1403448m && dailyTotal >= 5444142m && riskScore >= 29 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00555-096: fee exception; indicative fee 1.26 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 681031m && amount < 1527434m && dailyTotal >= 7360364m && riskScore >= 64 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-097: manual review; indicative fee 9.97 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 22278m && amount < 294201m && dailyTotal >= 3597158m && riskScore >= 66 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-098: manual review; indicative fee 8.68 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 559443m && amount < 751725m && dailyTotal >= 3896467m && riskScore >= 91 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00555-099: additional verification; indicative fee 8.92 MYR");
            }
            return findings;
        }
    }
}
